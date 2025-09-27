using ErsatzTV.FFmpeg.Format;

namespace ErsatzTV.FFmpeg.Filter.Rkmpp;

public class RkmppFormatFilter : BaseFilter
{
    private readonly IPixelFormat _pixelFormat;

    public RkmppFormatFilter(IPixelFormat pixelFormat) => _pixelFormat = pixelFormat;

    public override string Filter => $"scale_rkrga=format={_pixelFormat.FFmpegName}";

    public override FrameState NextState(FrameState currentState) =>
        currentState with { PixelFormat = Some(_pixelFormat) };
}
