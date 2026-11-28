// iOS's Reduce Motion setting, for Starflare.Ui.ReducedMotion.
#import <UIKit/UIKit.h>

extern "C" bool _starflareReduceMotion()
{
    return UIAccessibilityIsReduceMotionEnabled();
}
