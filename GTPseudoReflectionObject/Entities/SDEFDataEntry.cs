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

using GTPseudoReflectionObject.Utils;
namespace GTPseudoReflectionObject.Entities
{
    public class SDEFMetaDataEntry
    {
        public string Name { get; set; }
        public ushort TypeOrIndex { get; set; }
        public bool HasCustomType { get; set; }

        public ushort ArrayCategoryIndex { get; set; }
        public bool ArrayHasCustomType { get; set; }
        public uint ArrayLength { get; set; }

        public override string ToString()
            => Name;
    }

}
