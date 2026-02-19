using System;
using System.Collections.Generic;

public interface IFileSystemItem
{
    string GetName();
    void PrintInfo(string indent = "");
}

public class FileItem : IFileSystemItem
{
    private string _name;

    public FileItem(string name)
    {
        _name = name;
    }

    public string GetName()
    {
        return _name;
    }

    public void PrintInfo(string indent = "")
    {
        Console.WriteLine($"{indent}Файл: {_name}");
    }
}

public class Folder : IFileSystemItem
{
    private string _name;
    private List<IFileSystemItem> _items = new List<IFileSystemItem>();

    public Folder(string name)
    {
        _name = name;
    }

    public string GetName()
    {
        return _name;
    }

    public void Add(IFileSystemItem item)
    {
        _items.Add(item);
    }

    public void Remove(IFileSystemItem item)
    {
        _items.Remove(item);
    }

    public void PrintInfo(string indent = "")
    {
        Console.WriteLine($"{indent}Папка: {_name}");

        foreach (var item in _items)
        {
            item.PrintInfo(indent + "   ");
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        IFileSystemItem file1 = new FileItem("document.txt");
        IFileSystemItem file2 = new FileItem("photo.jpg");
        IFileSystemItem file3 = new FileItem("notes.docx");

        Folder subFolder = new Folder("Мои документы");
        subFolder.Add(file1);
        subFolder.Add(file3);

        Folder root = new Folder("Главная папка");
        root.Add(file2);
        root.Add(subFolder);

        root.PrintInfo();
        Console.ReadLine();
    }
}
