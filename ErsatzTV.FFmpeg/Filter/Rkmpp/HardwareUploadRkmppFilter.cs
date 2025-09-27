namespace ErsatzTV.FFmpeg.Filter.Rkmpp;

public class HardwareUploadRkmppFilter : BaseFilter
{
    private readonly bool _setFormat;

    public HardwareUploadRkmppFilter(bool setFormat) => _setFormat = setFormat;

    public override string Filter => _setFormat switch
    {
        false => "hwupload",
        true => "format=drm_prime|nv12|nv15|yuv420p|yuv444p|argb,hwupload"
    };

    public override FrameState NextState(FrameState currentState) =>
        currentState with { FrameDataLocation = FrameDataLocation.Hardware };
}
