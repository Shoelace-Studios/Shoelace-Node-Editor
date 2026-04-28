namespace ShoelaceStudios.NodeTree.Editor
{
    public interface INodeTreeSelectable
    {
        bool IsSelected { get; set; }
        void OnSelect();
        void OnDeselect();
    }
}