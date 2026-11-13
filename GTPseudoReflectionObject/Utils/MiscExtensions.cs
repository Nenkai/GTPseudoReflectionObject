//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/GTPseudoReflectionObject
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.IO;
using Syroot.BinaryData;

namespace GTPseudoReflectionObject.Utils
{
    public static class MiscExtensions
    {
        public static void AlignWithValue(this BinaryStream bs, int alignment, byte val)
        {
            long pos = bs.Position;
            bs.Align(alignment, true);
            long endPos = bs.Position;
            bs.Position = pos;
            for (int i = 0; i < endPos - pos; i++)
                bs.WriteByte(val);
        }
    }
}
