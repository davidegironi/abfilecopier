#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.FileCopier.Objects;
using NCrontab;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Serialization;

namespace AB.FileCopier
{
    public class ABFileCopier
    {
        private readonly FileCopierXML filecopier = null;

        public const string FileCopierDefaultFileName = "FileCopier.xml";

        public ABFileCopier(string filename)
        {
            //load from configuration file
            try
            {
                string xmlText = File.ReadAllText(filename);
                XmlSerializer serializer = new XmlSerializer(typeof(FileCopierXML));
                filecopier = (FileCopierXML)serializer.Deserialize(new StringReader(xmlText));
            }
            catch
            { }
        }

        /// <summary>
        /// Perform a copy
        /// </summary>
        /// <param name="messages"></param>
        /// <param name="errors"></param>
        public void PerformCopy(ref string[] messages, ref string[] errors)
        {
            messages = new string[] { };
            errors = new string[] { };

            if (filecopier == null)
            {
                errors = errors.Concat(new string[] { "Config file was not loaded." }).ToArray();
                return;
            }

            try
            {
                foreach (FilesXML file in filecopier.Files)
                {
                    if (file.NextOccurrence < DateTime.Now || file.NextOccurrence == null)
                    {
                        CrontabSchedule c = CrontabSchedule.Parse(file.Cron);
                        file.NextOccurrence = c.GetNextOccurrence(DateTime.Now, DateTime.Now.AddYears(1));

                        bool oneisdone = false;

                        string orig = file.Orig;
                        orig = orig.Replace("%date%", String.Format("{0:yyyy-MM-dd}", DateTime.Now));
                        orig = orig.Replace("%time%", String.Format("{0:hh-mm}", DateTime.Now));

                        foreach (string dest in file.Dests)
                        {
                            try
                            {
                                bool trycopy = false;
                                if (File.Exists(dest))
                                {
                                    if (file.OverWrite)
                                        trycopy = true;
                                }
                                else
                                    trycopy = true;
                                if (trycopy)
                                {
                                    File.Copy(orig, dest, file.OverWrite);
                                    messages = messages.Concat(new string[] { "Success Copy: \"" + orig + "\" copied to \"" + dest + "\" successfully" }).ToArray();
                                    oneisdone = true;
                                }
                            }
                            catch
                            {
                                errors = errors.Concat(new string[] { "Error Copy: \"" + orig + "\" can no be copied to \"" + dest + "\"" }).ToArray();
                                continue;
                            }
                        }

                        if (file.Move && oneisdone)
                        {
                            try
                            {
                                File.Delete(orig);
                                messages = messages.Concat(new string[] { "Success Move: \"" + orig + "\" deleted successfully" }).ToArray();
                                oneisdone = true;
                            }
                            catch
                            {
                                errors = errors.Concat(new string[] { "Error Move: \"" + orig + "\" can not be deleted" }).ToArray();
                                continue;
                            }
                        }
                    }
                }

                foreach (FoldersXML folder in filecopier.Folders)
                {
                    if (folder.NextOccurrence < DateTime.Now || folder.NextOccurrence == null)
                    {
                        CrontabSchedule c = CrontabSchedule.Parse(folder.Cron);
                        folder.NextOccurrence = c.GetNextOccurrence(DateTime.Now, DateTime.Now.AddYears(1));

                        List<string> files = new List<string>();
                        try
                        {
                            string filemask = "*.*";
                            if (folder.FileMask != null)
                            {
                                if (folder.FileMask.CompareTo("") != 0)
                                    filemask = folder.FileMask;
                            }
                            string[] filepaths = Directory.GetFiles(folder.Orig, filemask);
                            foreach (string filepath in filepaths)
                            {
                                files.Add(filepath);
                            }

                        }
                        catch
                        {
                            errors = errors.Concat(new string[] { "Error Folder: " + "getting files from directory \"" + folder.Orig + "\"" }).ToArray();
                            continue;
                        }

                        foreach (string file in files)
                        {
                            bool oneisdone = false;

                            string orig = file;
                            orig = orig.Replace("%date%", String.Format("{0:yyyy-MM-dd}", DateTime.Now));
                            orig = orig.Replace("%time%", String.Format("{0:hh-mm}", DateTime.Now));

                            foreach (string destfolder in folder.Dests)
                            {
                                try
                                {
                                    if (!Directory.Exists(destfolder))
                                        Directory.CreateDirectory(destfolder);
                                }
                                catch
                                {
                                    errors = errors.Concat(new string[] { "Error FolderCopy: \"" + destfolder + "\" can no be created" }).ToArray();
                                    continue;
                                }

                                string dest = destfolder + "\\" + Path.GetFileName(file);

                                try
                                {
                                    bool trycopy = false;
                                    if (File.Exists(dest))
                                    {
                                        if (folder.OverWrite)
                                            trycopy = true;
                                    }
                                    else
                                        trycopy = true;
                                    if (trycopy)
                                    {
                                        File.Copy(orig, dest, folder.OverWrite);
                                        messages = messages.Concat(new string[] { "Success FolderCopy: \"" + orig + "\" copied to \"" + dest + "\" successfully" }).ToArray();
                                        oneisdone = true;
                                    }
                                }
                                catch
                                {
                                    errors = errors.Concat(new string[] { "Error FolderCopy: \"" + orig + "\" can no be copied to \"" + dest + "\"" }).ToArray();
                                    continue;
                                }
                            }

                            if (folder.Move && oneisdone)
                            {
                                try
                                {
                                    File.Delete(orig);
                                    messages = messages.Concat(new string[] { "Success FolderMove: \"" + orig + "\" deleted successfully" }).ToArray();
                                    oneisdone = true;
                                }
                                catch
                                {
                                    messages = messages.Concat(new string[] { "Error FolderMove: \"" + orig + "\" can not be deleted" }).ToArray();
                                    continue;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                errors = errors.Concat(new string[] { "Error: " + "Thrown Error : " + ex.StackTrace }).ToArray();
            }
        }
    }
}
