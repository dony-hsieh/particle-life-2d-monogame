using Microsoft.Xna.Framework;
using ParticleLife2D.DesktopGL.Extensions;
using System;

namespace ParticleLife2D.DesktopGL.Application.Gui;

public struct OklabColor
{
    public float L;
    public float A;
    public float B;

    public OklabColor(float l, float a, float b)
    {
        L = l;
        A = a;
        B = b;
    }
}

public class ColorScaleMapping
{
    private OklabColor[] _oklabColorStops;
    private Color[] _colorScales;

    public ColorScaleMapping(Color[] colorStopArray, int scaleNumber)
    {
        if (colorStopArray.Length < 2)
        {
            throw new ArgumentException("The number of color stops must be at least 2.", nameof(colorStopArray));
        }
        if (scaleNumber < colorStopArray.Length)
        {
            throw new ArgumentException(
                "The scaleNumber cannot be less than the length of colorStopArray.", nameof(scaleNumber));
        }

        _oklabColorStops = new OklabColor[colorStopArray.Length];
        _colorScales = new Color[scaleNumber];

        CreateOklabColorStops(colorStopArray);
        CreateColorScales();
    }

    public Color GetColor(float norm)
    {
        norm = Math.Clamp(norm, 0.0f, 1.0f);
        return _colorScales[(int)(norm * (_colorScales.Length - 1))];
    }

    public uint GetColorAbgr(float norm)
    {
        norm = Math.Clamp(norm, 0.0f, 1.0f);
        return _colorScales[(int)(norm * (_colorScales.Length - 1))].ToAbgrUint();
    }

    private void CreateOklabColorStops(Color[] colorStopArray)
    {
        Color rgbColorStop;
        double linearR, linearG, linearB;
        double l, m, s;

        for (int i = 0; i < colorStopArray.Length; i++)
        {
            rgbColorStop = colorStopArray[i];

            // Convert sRGB space to linear RGB space
            linearR = GammaToLinear(rgbColorStop.R);
            linearG = GammaToLinear(rgbColorStop.G);
            linearB = GammaToLinear(rgbColorStop.B);

            // Compute l, m, and s by linear RGB (multiply linear RGB by first matrix)
            l = 0.4122214708 * linearR + 0.5363325363 * linearG + 0.0514459929 * linearB;
            m = 0.2119034982 * linearR + 0.6806995451 * linearG + 0.1073969566 * linearB;
            s = 0.0883024619 * linearR + 0.2817188376 * linearG + 0.6299787005 * linearB;

            // Compute cube root of l, m, and s (got <l', m', s'>)
            l = Math.Cbrt(l);
            m = Math.Cbrt(m);
            s = Math.Cbrt(s);

            // Compute L, A, and B (multiply <l', m', s'> by second matrix)
            _oklabColorStops[i] = new OklabColor(
                (float)(0.2104542553f * l + 0.7936177850f * m - 0.0040720468f * s),
                (float)(1.9779984951f * l - 2.4285922050f * m + 0.4505937099f * s),
                (float)(0.0259040371f * l + 0.7827717662f * m - 0.8086757660f * s));
        }
    }

    private void CreateColorScales()
    {
        float colorStopStep = 1.0f / (_oklabColorStops.Length - 1);
        float vStep = 1.0f / (_colorScales.Length - 1);
        float v = 0.0f;

        int lerpIndex;
        OklabColor lerpColor;

        _colorScales[0] = OklabToRgb(in _oklabColorStops[0]);
        _colorScales[_colorScales.Length - 1] = OklabToRgb(in _oklabColorStops[_oklabColorStops.Length - 1]);

        // Compute color lerps
        for (int i = 1; i < _colorScales.Length - 1; i++)
        {
            v += vStep;
            lerpIndex = (int)(v / colorStopStep);
            lerpColor = Lerp(
                in _oklabColorStops[lerpIndex],
                in _oklabColorStops[lerpIndex + 1],
                (v - lerpIndex * colorStopStep) / colorStopStep);

            _colorScales[i] = OklabToRgb(in lerpColor);
        }
    }

    private static double GammaToLinear(byte c)
    {
        double normC = (double)c / 255;
        return (normC <= 0.04045)
            ? (normC / 12.92)
            : Math.Pow((normC + 0.055) / 1.055, 2.4);
    }

    private static double LinearToGamma(double c)
    {
        return (c <= 0.0031308)
            ? (12.92 * c)
            : (1.055 * Math.Pow(c, 1 / 2.4) - 0.055);
    }

    private static OklabColor Lerp(in OklabColor color0, in OklabColor color1, float t)
    {
        t = Math.Clamp(t, 0.0f, 1.0f);
        return new OklabColor(
            (1.0f - t) * color0.L + t * color1.L,
            (1.0f - t) * color0.A + t * color1.A,
            (1.0f - t) * color0.B + t * color1.B);
    }

    private static Color OklabToRgb(in OklabColor oklabColor)
    {
        // Compute l, m, and s by OkLAB, then cube them
        double l = Math.Pow(oklabColor.L + 0.3963377774 * oklabColor.A + 0.2158037573 * oklabColor.B, 3);
        double m = Math.Pow(oklabColor.L - 0.1055613458 * oklabColor.A - 0.0638541728 * oklabColor.B, 3);
        double s = Math.Pow(oklabColor.L - 0.0894841775 * oklabColor.A - 1.2914855480 * oklabColor.B, 3);

        // Compute linear RGB by l, m, and s
        double linearR = 4.0767416621 * l - 3.3077115913 * m + 0.2309699292 * s;
        double linearG = -1.2684380046 * l + 2.6097574011 * m - 0.3413193965 * s;
        double linearB = -0.0041960863 * l - 0.7034186147 * m + 1.7076147010 * s;

        // Convert linear RGB to sRGB
        return new Color(
            Math.Clamp((int)(255 * LinearToGamma(linearR)), 0, 255),
            Math.Clamp((int)(255 * LinearToGamma(linearG)), 0, 255),
            Math.Clamp((int)(255 * LinearToGamma(linearB)), 0, 255));
    }
}
