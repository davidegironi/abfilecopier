using NUnit.Framework;
using System.IO;

namespace AB.FileCopier.Test
{
    [TestFixture]
    public class ABFileCopierTest
    {
        ABFileCopier filecopier = null;
        public ABFileCopierTest()
        {
            Directory.SetCurrentDirectory(TestContext.CurrentContext.TestDirectory);

            filecopier = new ABFileCopier("FileCopier.xml");
        }

        [Test]
        public void Test1()
        {
            string[] messages = new string[] { };
            string[] errors = new string[] { };

            if (Directory.Exists("testfile2"))
                Directory.Delete("testfile2", true);
            Directory.CreateDirectory("testfile2");
            if (Directory.Exists("testdir1-1"))
                Directory.Delete("testdir1-1", true);
            if (Directory.Exists("testdir1-2"))
                Directory.Delete("testdir1-2", true);

            if (Directory.Exists("testdir1-1"))
                Directory.Delete("testdir1-1", true);
            if (Directory.Exists("testdir1-2"))
                Directory.Delete("testdir1-2", true);

            Assert.That(File.Exists("testfile1\\test1.txt"), Is.EqualTo(true));
            Assert.That(File.Exists("testfile1\\test2.txt"), Is.EqualTo(true));
            Assert.That(File.Exists("testfile2\\test1-1.txt"), Is.EqualTo(false));
            Assert.That(File.Exists("testfile2\\test1-2.txt"), Is.EqualTo(false));
            Assert.That(File.Exists("testfile2\\test2-2.txt"), Is.EqualTo(false));
            Assert.That(Directory.Exists("testdir1-1"), Is.EqualTo(false));
            Assert.That(Directory.Exists("testdir1-2"), Is.EqualTo(false));

            filecopier.PerformCopy(ref messages, ref errors);
            Assert.That(messages.Length, Is.EqualTo(8));
            Assert.That(errors.Length, Is.EqualTo(0));
            Assert.That(File.Exists("testfile1\\test1.txt"), Is.EqualTo(true));
            Assert.That(File.Exists("testfile1\\test2.txt"), Is.EqualTo(false));
            Assert.That(File.Exists("testfile2\\test1-1.txt"), Is.EqualTo(true));
            Assert.That(File.Exists("testfile2\\test1-2.txt"), Is.EqualTo(true));
            Assert.That(File.Exists("testfile2\\test2-2.txt"), Is.EqualTo(true));
            Assert.That(Directory.Exists("testdir1-1"), Is.EqualTo(true));
            Assert.That(Directory.Exists("testdir1-2"), Is.EqualTo(true));
        }
    }
}
