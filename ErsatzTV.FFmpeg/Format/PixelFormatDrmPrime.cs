namespace ErsatzTV.FFmpeg.Format;

public class PixelFormatDrmPrime(string name, int bitDepth = 8) : IPixelFormat
{
    public string Name { get; } = name;

    public string FFmpegName => "drm_prime";

    public int BitDepth { get; } = bitDepth;
}
