// The Unity player entry point supplied by the macOS standalone support module.
#import <AppKit/AppKit.h>
#import <objc/runtime.h>
#include <cstring>
extern int PlayerMain(int argc, const char** argv);

static void keepInactive(id, SEL, BOOL) {}
static void keepInactiveNoArgument(id, SEL) {}
static BOOL disallowKeyWindow(id, SEL) { return NO; }
static void showWithoutKey(NSWindow* window, SEL, id sender) { [window orderFront:sender]; }
static void replace(Class type, SEL selector, IMP implementation) {
    Method method = class_getInstanceMethod(type, selector);
    if (method) class_replaceMethod(type, selector, implementation, method_getTypeEncoding(method));
}
int main(int argc, const char** argv) {
    bool quiet = false;
    for (int i=1; i<argc; ++i)
        if (strcmp(argv[i], "--screenshot")==0 || strcmp(argv[i], "--self-test")==0) quiet = true;
    if (quiet) {
        @autoreleasepool {
            Class playerApp = NSClassFromString(@"PlayerApplication");
            if (!playerApp) playerApp = [NSApplication class];
            replace(playerApp, @selector(activateIgnoringOtherApps:), (IMP)keepInactive);
            replace(playerApp, NSSelectorFromString(@"activate"), (IMP)keepInactiveNoArgument);
            replace([NSWindow class], @selector(canBecomeKeyWindow), (IMP)disallowKeyWindow);
            replace([NSWindow class], @selector(makeKeyAndOrderFront:), (IMP)showWithoutKey);
            NSApplication* app = [playerApp sharedApplication];
            [app setActivationPolicy:NSApplicationActivationPolicyAccessory];
        }
    }
    return PlayerMain(argc, argv);
}
