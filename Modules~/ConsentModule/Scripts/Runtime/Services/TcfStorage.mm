// TcfStorage's iOS half: the IAB TCF keys in NSUserDefaults, and Google UMP's reset.
// UMP is looked up at run time with NSClassFromString, so a build without the UMP pod still links;
// MAX's consent flow and the Google Mobile Ads plugin both add it.

#import <Foundation/Foundation.h>
#include <string.h>

extern "C"
{
    const char* FlowIoC_TcfStorage_ReadString(const char* key)
    {
        NSString* name = [NSString stringWithUTF8String:key];
        id value = [[NSUserDefaults standardUserDefaults] objectForKey:name];
        NSString* text = [value isKindOfClass:[NSString class]] ? (NSString*) value : @"";
        // Unity frees a returned string itself, so it must come from malloc.
        return strdup([text UTF8String]);
    }

    bool FlowIoC_TcfStorage_ResetUmp()
    {
        Class information = NSClassFromString(@"UMPConsentInformation");
        SEL sharedSelector = NSSelectorFromString(@"sharedInstance");
        SEL resetSelector = NSSelectorFromString(@"reset");

        if (information == nil || ![information respondsToSelector:sharedSelector])
            return false;

#pragma clang diagnostic push
#pragma clang diagnostic ignored "-Warc-performSelector-leaks"
        id shared = [information performSelector:sharedSelector];

        if (shared == nil || ![shared respondsToSelector:resetSelector])
            return false;

        [shared performSelector:resetSelector];
#pragma clang diagnostic pop
        return true;
    }

    int FlowIoC_TcfStorage_ClearKeys()
    {
        NSUserDefaults* defaults = [NSUserDefaults standardUserDefaults];
        int removed = 0;

        for (NSString* key in [[defaults dictionaryRepresentation] allKeys])
        {
            if (![key hasPrefix:@"IABTCF_"] && ![key hasPrefix:@"IABGPP_"])
                continue;

            [defaults removeObjectForKey:key];
            removed++;
        }

        return removed;
    }
}
