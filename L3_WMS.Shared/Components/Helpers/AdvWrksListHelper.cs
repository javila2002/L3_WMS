

namespace L3_WMS.Shared.Components.Helpers
{

    public enum InsertingMode
    {
        LineaModel,
        ComplexModel
    }

    public enum ModelContentResponse
    {
        Ok,
        Inserted,
        Edited,
        Deleted,
        Refresh
    }


    public enum ListState
    {
        ReadOnly,
        Updating,
        Inserting
    }
    public enum AdvWrksListModalStatus
    {
        ISReading,
        ISInserting,
        IsUpdating,
        IsDeleting

    }

}
