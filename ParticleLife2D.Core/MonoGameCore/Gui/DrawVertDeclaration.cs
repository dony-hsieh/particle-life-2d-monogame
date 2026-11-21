/*
-----------------------------------------------------------------------------
Portions of this file are derived from the examples of Hexa.NET.ImGui
(https://github.com/HexaEngine/Hexa.NET.ImGui/tree/main/Examples/ExampleMonoGame).

Modifications have been made for Particle Life 2D (MonoGame).

Copyright (c) 2022 Juna Meinhold
Source: https://github.com/HexaEngine/Hexa.NET.ImGui

Licensed under the MIT License.
-----------------------------------------------------------------------------

MIT License

Copyright (c) 2022 Juna Meinhold

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

**Naming Clause:**
The use of the "Hexa.NET" name, prefix, or any derivative thereof in the naming of derivative projects, redistributed packages, or modified versions is not permitted without explicit written permission from the original author (Juna Meinhold). Any usage of the Hexa.NET name outside of the official projects must clearly indicate that it is not an official Hexa.NET package.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
*/

using Hexa.NET.ImGui;
using Microsoft.Xna.Framework.Graphics;

namespace ParticleLife2D.Core.MonoGameCore.Gui;

public static class DrawVertDeclaration
{
    public static readonly VertexDeclaration Declaration;

    public static readonly int Size;

    static unsafe DrawVertDeclaration()
    {
        Size = sizeof(ImDrawVert);

        VertexElement position = new(0, VertexElementFormat.Vector2, VertexElementUsage.Position, 0);
        VertexElement uv = new(8, VertexElementFormat.Vector2, VertexElementUsage.TextureCoordinate, 0);
        VertexElement color = new(16, VertexElementFormat.Color, VertexElementUsage.Color, 0);

        Declaration = new VertexDeclaration(Size, position, uv, color);
    }
}
