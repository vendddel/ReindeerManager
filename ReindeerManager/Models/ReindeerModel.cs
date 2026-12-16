using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReindeerManager.Models
{
    public class ReindeerModel
    {
        private string _filename = "reindeer.txt";
        public List<string> LoadReindeers()
        {
            return File.ReadAllLines(_filename).ToList();
        }

        public void SaveReindeers(List<string> lista)
        {
            File.WriteAllLines(_filename, lista);
        }
    }
}
