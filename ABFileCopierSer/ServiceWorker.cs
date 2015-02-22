#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using AB.FileCopier.Service.Objects;
using NCrontab;

namespace AB.FileCopier.Service
{
    public class ServiceWorker
    {
        private readonly log4net.ILog log = null;
        
        private readonly FileCopierXML filecopier = null;

        private const string FileCopierDefaultFileName = "FileCopier.xml";

        public ServiceWorker()
        {
            //set current working directory and load logger files
            Directory.SetCurrentDirectory(System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location));
            log4net.Config.XmlConfigurator.Configure(new FileInfo("Config.log4net"));
            log = log4net.LogManager.GetLogger("MainLogger");

            //load services from configuration file
            try
            {
                string xmlText = File.ReadAllText(FileCopierDefaultFileName);
                XmlSerializer serializer = new XmlSerializer(typeof(FileCopierXML));
                filecopier = (FileCopierXML)serializer.Deserialize(new StringReader(xmlText));
            }
            catch
            {
                log.Error("Error: Can not Load \"" + FileCopierDefaultFileName + "\"");
            }
        }

        public void Do()
        {
            //we are here every seconds, if this service is not already running

            log.Info("starting...");

            if (filecopier != null)
            {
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
                                        log.Info("Success Copy: \"" + orig + "\" copied to \"" + dest + "\" successfully");
                                        oneisdone = true;
                                    }
                                }
                                catch
                                {
                                    log.Error("Error Copy: \"" + orig + "\" can no be copied to \"" + dest+ "\"");
                                    continue;
                                }
                            }

                            if (file.Move && oneisdone)
                            {
                                try
                                {
                                    File.Delete(orig);
                                    log.Info("Success Move: \"" + orig + "\" deleted successfully");
                                    oneisdone = true;
                                }
                                catch
                                {
                                    log.Error("Error Move: \"" + orig + "\" can not be deleted");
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
                                log.Error("Error Folder: " + "getting files from directory \"" + folder.Orig + "\"");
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
                                            log.Info("Success FolderCopy: \"" + orig + "\" copied to \"" + dest + "\" successfully");
                                            oneisdone = true;
                                        }
                                    }
                                    catch
                                    {
                                        log.Error("Error FolderCopy: \"" + orig + "\" can no be copied to \"" + dest + "\"");
                                        continue;
                                    }
                                }

                                if (folder.Move && oneisdone)
                                {
                                    try
                                    {
                                        File.Delete(orig);
                                        log.Info("Success FolderMove: \"" + orig + "\" deleted successfully");
                                        oneisdone = true;
                                    }
                                    catch
                                    {
                                        log.Error("Error FolderMove: \"" + orig + "\" can not be deleted");
                                        continue;
                                    }
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    log.Error("Error: " + "Thrown Error : " + ex.StackTrace);
                }
            }
            else
            {
                log.Error("Error: Not loaded \"" + FileCopierDefaultFileName + "\"");
            }
        }
    }
}
