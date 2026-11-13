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

namespace GTPseudoReflectionObject.Entities
{
    public class SDEFMetaDataCategory
    {
        public string Name { get; set; }
        public List<SDEFMetaDataEntry> Entries = new List<SDEFMetaDataEntry>();

        public override string ToString()
            => $"{Name} ({Entries.Count} entries)";
    }
}
