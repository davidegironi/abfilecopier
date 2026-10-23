#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System.IO;

namespace AB.FileCopier.Service
{
#if NETFRAMEWORK
    public class ServiceWorker
#else
    public class ServiceWorker : AB.Service.ABServiceBase
#endif
    {
        private readonly log4net.ILog log = null;

        private readonly ABFileCopier filecopier = null;

        public ServiceWorker()
        {
            //set current working directory and load logger files
            Directory.SetCurrentDirectory(System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location));
            log4net.Config.XmlConfigurator.Configure(new FileInfo("Config.log4net"));
            log = log4net.LogManager.GetLogger("MainLogger");

#if !NETFRAMEWORK
            ServiceManager = new AB.Service.ABServiceManager(60, Do);
#endif

            //load filecopier
            filecopier = new ABFileCopier(ABFileCopier.FileCopierDefaultFileName);
        }

        public void Do()
        {
            //we are here every seconds, if this service is not already running

            log.Info("starting...");

            string[] messages = new string[] { };
            string[] errors = new string[] { };

            filecopier.PerformCopy(ref messages, ref errors);
            foreach (string message in messages)
                log.Info(message);
            foreach (string error in errors)
                log.Info(error);
        }
    }
}
