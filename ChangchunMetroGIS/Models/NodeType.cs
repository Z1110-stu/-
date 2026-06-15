namespace ChangchunMetroGIS.Models
{
    public class NodeType
    {
        public int NodeTypeId { get; set; }
        public string TypeName { get; set; }
        public string SymbolName { get; set; }
        public string Description { get; set; }

        public override string ToString()
        {
            return TypeName;
        }
    }
}
