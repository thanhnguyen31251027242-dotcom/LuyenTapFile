using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
namespace LuyenTapFile.Luyentap_file
{
    internal class Luyentap
    {
        //get toan bo thu muc con va file
        static void DanhsachThumucFile(string path)
        {
            string[] thumucs = Directory.GetDirectories(path);
            string[] files = Directory.GetFiles(path);
            //xuat danh sach
            foreach (string file in files)
            {
                Console.WriteLine(file);
            }
            foreach (string tm in thumucs)
            {
                Console.WriteLine(tm);
                DanhsachThumucFile(tm);
            }
        }
        static void Main(string[] args)
        {
            //get ten thu muc
            DirectoryInfo CurDir = new DirectoryInfo(".");
            Console.WriteLine(CurDir.FullName);

            DirectoryInfo Duongdan = new DirectoryInfo(@"C:\123\text");
            Console.WriteLine(Duongdan);

            //Tao thu muc
            //cach 1
            DirectoryInfo tm1 = new DirectoryInfo(@"C:\Tuhoc.cc");
            tm1.Create();

            //cach 2
            string path = @"C:\Tuhoc1.cc";
            Directory.CreateDirectory(path);


            //kiem tra xem thu muc co ton tai hay chua
            if (Directory.Exists(path))
            {
                Console.WriteLine("thu muc da ton tai");
            }
            else
            {
                Console.WriteLine("thu muc khong ton tai");
            }

            //xoa thu muc
            Directory.Delete(path);


            //getfile
            string path1 = @"C:\Tuhoc.cc";
            string[] danhsach = Directory.GetFiles(path1);
            Console.WriteLine($"nhung file nam trong {path1} la: ");
            foreach(string file in danhsach)
            { Console.WriteLine(file); }


            // get toan bo ten file va thu muc con
            string path2 = @"C:\Tuhoc.cc";
            Console.WriteLine($"toan bo ten file va thu muc con {path2}: ");
            DanhsachThumucFile(path2);


            //Tim kiem file
            DirectoryInfo mydata = new DirectoryInfo(@"C:\Tuhoc.cc");
            FileInfo[] txtFiles = mydata.GetFiles("*.txt", SearchOption.AllDirectories);
            Console.WriteLine($"co {txtFiles.Length} thoa man ");
            foreach(FileInfo file in txtFiles)
            {
                Console.WriteLine(file);
            }

        }
    }
}
