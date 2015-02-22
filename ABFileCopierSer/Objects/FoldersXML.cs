#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace AB.FileCopier.Service.Objects
{
    [Serializable()]
    public class FoldersXML
    {
        [XmlElement("Cron")]
        public string Cron { get; set; }
        [XmlElement("NextOccurrence")]
        public Nullable<DateTime> NextOccurrence { get; set; }
        [XmlElement("Orig")]
        public string Orig { get; set; }
        [XmlElement("Move")]
        public bool Move { get; set; }
        [XmlElement("OverWrite")]
        public bool OverWrite { get; set; }
        [XmlArray("Dests")]
        [XmlArrayItem("Dest", typeof(string))]
        public List<string> Dests { get; set; }
        [XmlElement("FileMask")]
        public string FileMask { get; set; }
    }
}
