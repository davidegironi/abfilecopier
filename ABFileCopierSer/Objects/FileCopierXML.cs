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
    [XmlRoot("root")]
    public class FileCopierXML
    {
        [XmlArray("Files")]
        [XmlArrayItem("File", typeof(FilesXML))]
        public List<FilesXML> Files { get; set; }
        [XmlArray("Folders")]
        [XmlArrayItem("Folder", typeof(FoldersXML))]
        public List<FoldersXML> Folders { get; set; }
    }
}
