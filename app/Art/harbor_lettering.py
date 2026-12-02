"""Draw the game's harbor seal and inscription capitals using only Python's standard library."""
import json
import math
import struct
import zlib
from pathlib import Path

APP = Path(__file__).resolve().parents[1]
RES = APP / 'Assets/Resources'

# Centerlines are in a 12-unit cap height. The slanted ends imitate a broad reed nib.
# A space separates strokes and pairs of digits name points in this compact 0..9 grid.
CAPITALS = {
    'A': '09 40 89;26 66', 'B': '09 00 51 72 73 54 04;54 76 77 58 09',
    'C': '81 60 20 02 07 29 69 88', 'D': '09 00 50 82 87 59 09',
    'E': '70 00 09 79;04 54', 'F': '70 00 09;04 54',
    'G': '81 60 20 02 07 29 69 88 85 55', 'H': '00 09;80 89;04 84',
    'I': '00 40;20 29;09 49', 'J': '50 57 39 19 07',
    'K': '00 09;70 04 79', 'L': '00 09 79', 'M': '09 00 45 80 89',
    'N': '09 00 89 80', 'O': '20 60 82 87 69 29 07 02 20',
    'P': '09 00 50 72 73 55 05', 'Q': '20 60 82 87 69 29 07 02 20;55 89',
    'R': '09 00 50 72 73 55 05;45 89', 'S': '71 50 20 02 13 65 77 59 29 08',
    'T': '00 80;40 49', 'U': '00 07 29 59 77 70', 'V': '00 49 80',
    'W': '00 29 45 69 80', 'X': '00 79;70 09', 'Y': '00 44 80;44 49',
    'Z': '00 70 09 79',
}


def png(path, w, h, pixels):
    def chunk(kind, content):
        crc = zlib.crc32(kind + content)
        return struct.pack('>I', len(content)) + kind + content + struct.pack('>I', crc)

    header = struct.pack('>IIBBBBB', w, h, 8, 6, 0, 0, 0)
    rows = b''.join(b'\0' + pixels[i:i + w*4] for i in range(0, len(pixels), w*4))
    path.write_bytes(b'\x89PNG\r\n\x1a\n' + chunk(b'IHDR', header)
                     + chunk(b'IDAT', zlib.compress(rows, 9)) + chunk(b'IEND', b''))


class Canvas:
    """Supersampled polygon rasterizer for the two small vector illustrations."""

    def __init__(self, width, height, scale=3):
        self.width = width
        self.height = height
        self.scale = scale
        self.rows = [bytearray(width * scale * 4) for _ in range(height * scale)]

    def polygon(self, points, color):
        pigment = bytes.fromhex(color + 'ff')
        edges = list(zip(points, points[1:] + points[:1]))
        first = max(0, math.floor(min(y for _, y in points) * self.scale))
        last = min(len(self.rows), math.ceil(max(y for _, y in points) * self.scale))
        for row in range(first, last):
            y = (row + .5) / self.scale
            crossings = sorted(x0 + (y-y0)*(x1-x0)/(y1-y0)
                               for (x0,y0),(x1,y1) in edges if min(y0,y1) <= y < max(y0,y1))
            for x0,x1 in zip(crossings[::2], crossings[1::2]):
                left = max(0, math.ceil(x0*self.scale - .5))
                right = min(self.width*self.scale, math.ceil(x1*self.scale - .5))
                if right > left:
                    self.rows[row][left*4:right*4] = pigment * (right-left)

    def write(self, path):
        pixels = bytearray()
        for y in range(self.height):
            rows = self.rows[y*self.scale:(y+1)*self.scale]
            for x in range(self.width):
                offset = x*self.scale*4
                samples = b''.join(row[offset:offset+self.scale*4] for row in rows)
                coverage = sum(samples[3::4]) / 255
                if coverage:
                    pixels.extend(round(sum(samples[i::4]) / coverage) for i in range(3))
                    pixels.append(round(255*coverage/self.scale**2))
                else:
                    pixels.extend((0,0,0,0))
        png(path, self.width, self.height, pixels)


def draw_atlas():
    cell_width, cell_height, columns = 32, 38, 13
    atlas = Canvas(columns * cell_width, cell_height * 2)
    widths = []
    for index, drawing in enumerate(CAPITALS.values()):
        base_x = (index % columns) * cell_width
        base_y = (index // columns) * cell_height
        farthest = 0
        for stroke in drawing.split(';'):
            points = [(int(x)*2.65, int(y)*2.75) for x,y in stroke.split()]
            farthest = max(farthest, *(x for x,_ in points))
            for (x0,y0),(x1,y1) in zip(points, points[1:]):
                # Offset the stroke on its normal and use small squared terminals.
                dx, dy = x1-x0, y1-y0
                length = math.hypot(dx, dy)
                nx, ny = -dy/length, dx/length
                half = 1.5 if abs(ny) < .6 else 1.15
                xs = base_x+3+x0-dx*.65/length
                ys = base_y+6+y0-dy*.65/length
                xe = base_x+3+x1+dx*.65/length
                ye = base_y+6+y1+dy*.65/length
                atlas.polygon([(xs+half*nx,ys+half*ny),(xe+half*nx,ye+half*ny),
                               (xe-half*nx,ye-half*ny),(xs-half*nx,ys-half*ny)], '243e3f')
        widths.append(math.ceil(farthest+6))
    atlas.write(RES/'CityType.png')
    metrics = dict(alphabet=''.join(CAPITALS), cellWidth=cell_width, cellHeight=cell_height,
                   columns=columns, tracking=2, space=10, widths=widths)
    (RES/'TypeMetrics.json').write_text(json.dumps(metrics, indent=2)+'\n')


def draw_seal():
    # A square-rigged coasting boat entering the ochre headlands at sundown.
    # Colors echo the Trading Post's ochre timber, white plaster and terracotta.
    seal = Canvas(512,512)
    points = [(72,22),(440,22),(474,38),(490,72),(490,440),(474,474),
              (440,490),(72,490),(38,474),(22,440),(22,72),(38,38)]
    seal.polygon(points,'183f46')
    seal.polygon([(91,81),(405,81),(433,109),(433,399),(409,428),
                  (103,428),(79,400),(79,109)],'327779')
    seal.polygon([(79,277),(166,224),(217,237),(272,206),(356,230),(433,201),
                  (433,332),(79,332)],'c58357')
    seal.polygon([(79,301),(160,263),(257,274),(344,251),(433,264),(433,340),(79,340)],'e5bf81')
    seal.polygon([(79,310),(433,294),(433,399),(409,428),(103,428),(79,400)],'275e66')
    sun = [(365+31*math.cos(i*math.tau/32),148+31*math.sin(i*math.tau/32)) for i in range(32)]
    seal.polygon(sun,'f1cc83')
    seal.polygon([(130,322),(184,331),(333,323),(386,290),(360,338),(323,354),
                  (188,362),(157,352)],'2c3636')
    seal.polygon([(132,320),(184,327),(331,320),(387,288),(380,302),
                  (331,330),(183,338),(144,330)],'bb6c47')
    seal.polygon([(240,120),(249,120),(264,326),(253,327)],'5b4638')
    seal.polygon([(148,170),(340,129),(346,137),(150,178)],'5b4638')
    seal.polygon([(158,176),(336,139),(325,183),(331,250),(169,282),(179,224)],'f4dfb0')
    seal.polygon([(158,176),(179,224),(169,282),(197,276),(202,217),(182,171)],'ebca91')
    seal.polygon([(296,147),(287,204),(294,257),(306,254),(299,202),(310,144)],'d1ac75')
    seal.polygon([(195,389),(244,381),(321,378),(288,386),(221,392)],'73aaa1')
    seal.polygon([(113,375),(163,370),(209,368),(180,375),(137,379)],'659c99')
    seal.write(APP/'Assets/Generated/AegeanIcon.png')


if __name__ == '__main__':
    draw_atlas()
    draw_seal()
