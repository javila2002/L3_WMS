

namespace L3_WMS.Shared.Components.Helpers
{

    public enum InsertingMode
    {
        LineaModel,
        ComplexModel
    }

    public enum ModalContentResponse
    {
        Ok,
        Inserted,
        Edited,
        Deleted,
        Refresh,
        Canceled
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
