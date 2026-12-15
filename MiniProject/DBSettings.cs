using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace MiniProject
{
    internal class DBSettings
    {
        public const string DatabaseFilename = "DonationsProj.db";
        public const SQLiteOpenFlags Flags = SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache;
        public static string DatabasePath => Path.Combine(FileSystem.AppDataDirectory, DatabaseFilename);
    }
}
