using System;

namespace AdressBook
{
    internal static class constants
    {
        internal const char seperationChar = ',';
        internal const string fileName = "store";
        internal const int min = 6;//minimum total values in an entry
        internal const string baseFolder = "contacts"; //name of file
        internal const string fileExtension = "csv"; //extension of file
        internal const string pathDivide = @"/";
        internal static string root()
        {
            return AppDomain.CurrentDomain.BaseDirectory;
        } //the root of the program
        internal static string path()
        {
            return root() + baseFolder + pathDivide + fileName + "." + fileExtension;
        } //the final path to the file
        internal const string preMadeErrorMsg = "I'm sorry dave, I'm afraid I can't do that";
    }
    internal partial class inputTypes //todo: create some sort of config thing
                                      //possible todo: auto-detect if database exists?
    {
        internal static bool file = true;
        internal static bool db = false;
    }
}
