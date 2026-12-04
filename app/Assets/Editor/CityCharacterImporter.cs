using System;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.AssetImporters;
using UnityEngine;

// Imports the tightly packed, single-skin glTF files produced by Tools/characters.
// Convert glTF's right-handed coordinates by reflecting X, including the quaternion axes.
[ScriptedImporter(3, "glb")]
public class CityCharacterImporter : ScriptedImporter {
    [Serializable] class Document {
        public Node[] nodes;
        public MeshData[] meshes;
        public Skin[] skins;
        public Motion[] animations;
        public Accessor[] accessors;
        public View[] bufferViews;
    }
    [Serializable] class Node { public string name; public float[] translation; public int[] children; }
    [Serializable] class MeshData { public Primitive[] primitives; }
    [Serializable] class Primitive { public Attributes attributes; public int indices; }
    [Serializable] class Attributes { public int POSITION, NORMAL, COLOR_0, JOINTS_0, WEIGHTS_0; }
    [Serializable] class Skin { public int[] joints; public int skeleton; }
    [Serializable] class Accessor { public int bufferView,count; }
    [Serializable] class View { public int byteOffset; }
    [Serializable] class Motion { public string name; public Channel[] channels; public Sampler[] samplers; }
    [Serializable] class Channel { public int sampler; public Target target; }
    [Serializable] class Target { public int node; public string path; }
    [Serializable] class Sampler { public int input,output; }

    public override void OnImportAsset(AssetImportContext ctx) {
        var bytes=File.ReadAllBytes(ctx.assetPath);
        int jsonLength=BitConverter.ToInt32(bytes,12);
        var data=JsonUtility.FromJson<Document>(Encoding.UTF8.GetString(bytes,20,jsonLength));
        int bin=28+jsonLength;
        int Offset(int accessor)=>bin+data.bufferViews[data.accessors[accessor].bufferView].byteOffset;
        float Float(int address)=>BitConverter.ToSingle(bytes,address);
        Vector3 VectorAt(int p)=>new Vector3(-Float(p),Float(p+4),Float(p+8));
        var prim=data.meshes[0].primitives[0];
        int count=data.accessors[prim.attributes.POSITION].count;
        var vertices=new Vector3[count];var normals=new Vector3[count];
        var colors=new Color32[count];var weights=new BoneWeight[count];
        int pos=Offset(prim.attributes.POSITION),norm=Offset(prim.attributes.NORMAL);
        int color=Offset(prim.attributes.COLOR_0),joint=Offset(prim.attributes.JOINTS_0);
        int weight=Offset(prim.attributes.WEIGHTS_0);
        byte Gamma(byte linear)=>(byte)Mathf.RoundToInt(255*Mathf.LinearToGammaSpace(linear/255f));
        for(int i=0;i<count;i++){
            vertices[i]=VectorAt(pos+12*i);normals[i]=VectorAt(norm+12*i);
            int c=color+4*i;colors[i]=new Color32(Gamma(bytes[c]),Gamma(bytes[c+1]),Gamma(bytes[c+2]),255);
            int j=joint+4*i,w=weight+4*i;
            weights[i]=new BoneWeight{
                boneIndex0=bytes[j],weight0=bytes[w]/255f,
                boneIndex1=bytes[j+1],weight1=bytes[w+1]/255f,
                boneIndex2=bytes[j+2],weight2=bytes[w+2]/255f,
                boneIndex3=bytes[j+3],weight3=bytes[w+3]/255f
            };
        }
        var indices=new int[data.accessors[prim.indices].count];
        int index=Offset(prim.indices);
        for(int i=0;i<indices.Length;i+=3){
            indices[i]=BitConverter.ToUInt16(bytes,index+2*i);
            indices[i+1]=BitConverter.ToUInt16(bytes,index+2*i+4);
            indices[i+2]=BitConverter.ToUInt16(bytes,index+2*i+2);
        }
        var root=new GameObject(Path.GetFileNameWithoutExtension(ctx.assetPath));
        var skin=data.skins[0];var bones=new Transform[skin.joints.Length];
        var bindposes=new Matrix4x4[bones.Length];var paths=new string[bones.Length];
        for(int i=0;i<bones.Length;i++){
            var node=data.nodes[skin.joints[i]];
            var bone=new GameObject(node.name).transform;bones[i]=bone;
            bone.SetParent(root.transform,false);
            var t=node.translation;bone.localPosition=new Vector3(-t[0],t[1],t[2]);
        }
        for(int i=0;i<bones.Length;i++){
            foreach(int child in data.nodes[skin.joints[i]].children??Array.Empty<int>())
                bones[child].SetParent(bones[i],false);
        }
        for(int i=0;i<bones.Length;i++){
            bindposes[i]=bones[i].worldToLocalMatrix;
            paths[i]=AnimationUtility.CalculateTransformPath(bones[i],root.transform);
        }
        var mesh=new Mesh{name="Painted figure",vertices=vertices,normals=normals,colors32=colors,triangles=indices,
            bindposes=bindposes,boneWeights=weights};
        mesh.RecalculateBounds();ctx.AddObjectToAsset("mesh",mesh);
        const string surface="Assets/Resources/CitySurface.shader";
        ctx.DependsOnSourceAsset(surface);
        var material=new Material(AssetDatabase.LoadAssetAtPath<Shader>(surface)){name="Painted surfaces"};
        ctx.AddObjectToAsset("paint",material);
        var render=root.AddComponent<SkinnedMeshRenderer>();
        render.quality=SkinQuality.Bone4;
        render.sharedMesh=mesh;render.sharedMaterial=material;render.bones=bones;render.rootBone=bones[skin.skeleton];
        var bounds=mesh.bounds;bounds.Expand(1.2f);render.localBounds=bounds;
        var player=root.AddComponent<Animation>();player.playAutomatically=false;
        foreach(var motion in data.animations){
            var clip=new AnimationClip{name=motion.name,legacy=true,frameRate=30,wrapMode=WrapMode.ClampForever};
            foreach(var channel in motion.channels){
                bool rotation=channel.target.path=="rotation";
                int components=rotation?4:3;
                var sampler=motion.samplers[channel.sampler];
                int n=data.accessors[sampler.input].count;
                int times=Offset(sampler.input),values=Offset(sampler.output);
                for(int c=0;c<components;c++){
                    var keys=new Keyframe[n];
                    float sign=(rotation?(c==1||c==2):c==0)?-1:1;
                    for(int k=0;k<n;k++)keys[k]=new Keyframe(Float(times+4*k),sign*Float(values+4*(components*k+c)));
                    var curve=new AnimationCurve(keys);
                    for(int k=0;k<n;k++){
                        AnimationUtility.SetKeyLeftTangentMode(curve,k,AnimationUtility.TangentMode.Linear);
                        AnimationUtility.SetKeyRightTangentMode(curve,k,AnimationUtility.TangentMode.Linear);
                    }
                    clip.SetCurve(paths[channel.target.node],typeof(Transform),
                        (rotation?"localRotation.":"localPosition.")+"xyzw"[c],curve);
                }
            }
            clip.EnsureQuaternionContinuity();ctx.AddObjectToAsset(motion.name,clip);
            player.AddClip(clip,motion.name);
        }
        ctx.AddObjectToAsset("character",root);ctx.SetMainObject(root);
    }
}
