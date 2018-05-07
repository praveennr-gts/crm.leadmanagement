using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using DbUp.Engine;
using DbUp.Engine.Transactions;

namespace Gabriels.CRM.DbUp
{
	public class RecursiveFileSystemScriptProvider : IScriptProvider
  {
    private readonly string directoryPath;
    private readonly Func<string, bool> filter;
    private readonly Encoding encoding;

    public RecursiveFileSystemScriptProvider(string directoryPath)
    {
      this.directoryPath = directoryPath;
      filter = null;
      encoding = Encoding.Default;
    }

    public RecursiveFileSystemScriptProvider(string directoryPath, Func<string, bool> filter)
    {
      this.directoryPath = directoryPath;
      this.filter = filter;
      encoding = Encoding.Default;
    }

    public RecursiveFileSystemScriptProvider(string directoryPath, Encoding encoding)
    {
      this.directoryPath = directoryPath;
      filter = null;
      this.encoding = encoding;
    }

	public RecursiveFileSystemScriptProvider(string directoryPath, Func<string, bool> filter, Encoding encoding)
    {
      this.directoryPath = directoryPath;
      this.filter = filter;
      this.encoding = encoding;
    }

    public IEnumerable<SqlScript> GetScripts(IConnectionManager connectionManager)
    {
      var source = Directory.GetFiles(directoryPath, "*.sql", SearchOption.AllDirectories).AsEnumerable();
      if (filter != null)
        source = source.Where(filter);
      return source.Select(x => SqlScript.FromFile(x, encoding)).ToList();
    }
  }
}

