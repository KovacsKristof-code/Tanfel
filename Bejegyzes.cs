namespace Tanfel
{
    internal class Bejegyzes
    {
        private string tanarNev;
        private string tantargy;
        private string osztaly;
        private int oraszam;

        public Bejegyzes(string tanarNev, string tantargy, string osztaly, int oraszam)
        {
            this.tanarNev = tanarNev;
            this.tantargy = tantargy;
            this.osztaly = osztaly;
            this.oraszam = oraszam;
        }

        public string TanarNev { get => tanarNev; set => tanarNev = value; }
        public string Tantargy { get => tantargy; set => tantargy = value; }
        public string Osztaly { get => osztaly; set => osztaly = value; }
        public int Oraszam { get => oraszam; set => oraszam = value; }

        public override string ToString()
        {
            return $"Tanár: {this.tanarNev}, Tantárgy: {this.tantargy}, Osztály: {this.osztaly}, Óraszám: {this.oraszam}";
        }
    }
}
