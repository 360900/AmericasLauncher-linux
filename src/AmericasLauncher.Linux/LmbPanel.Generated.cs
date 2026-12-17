// Linux accessor for the LMB console thumb's transform.
using Avalonia.Media;

namespace AmericasLauncher;

public partial class LmbPanel
{
    private TranslateTransform ThumbOffset => (TranslateTransform)ThumbOffsetOwner.RenderTransform!;
}
