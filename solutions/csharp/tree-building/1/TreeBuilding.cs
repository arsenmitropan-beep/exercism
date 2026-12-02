public class TreeBuildingRecord
{
    public int ParentId { get; set; }
    public int RecordId { get; set; }
}

public class Tree
{
    public int Id { get; set; }
    public int ParentId { get; set; }
    public List<Tree> Children { get; set; }
    public bool IsLeaf => Children.Count == 0;
}

public static class TreeBuilder
{
    public static Tree BuildTree(IEnumerable<TreeBuildingRecord> records)
    {
        if (records is null)
        {
            throw new ArgumentNullException(nameof(records));
        }

        var recordList = records as IList<TreeBuildingRecord> ?? new List<TreeBuildingRecord>(records);
        int count = recordList.Count;

        if (count == 0)
        {
            throw new ArgumentException("Records collection cannot be empty.", nameof(records));
        }

        var nodes = new Tree[count];

        foreach (var record in recordList)
        {
            int id = record.RecordId;
            int parentId = record.ParentId;

            if (id < 0 || id >= count || nodes[id] is not null)
            {
                throw new ArgumentException($"Invalid or duplicate RecordId: {id}.", nameof(records));
            }

            if (id == 0 && parentId != 0)
            {
                throw new ArgumentException("Root node must have ParentId equal to 0.", nameof(records));
            }

            if (id != 0 && parentId >= id)
            {
                throw new ArgumentException($"Non-root node {id} cannot have ParentId {parentId} >= Id.", nameof(records));
            }

            nodes[id] = new Tree
            {
                Id = id,
                ParentId = parentId,
                Children = new List<Tree>()
            };
        }

        for (int i = 1; i < count; i++)
        {
            Tree current = nodes[i];
            Tree parent = nodes[current.ParentId];
            parent.Children.Add(current);
        }

        return nodes[0];
    }
}