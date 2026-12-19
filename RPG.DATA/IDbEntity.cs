namespace RPG.DATA
{
    /// <summary>
    /// Contract shared by every entity stored in the database.
    /// - Id: primary key (convention: a property named "Id" is the key).
    /// - CreatedAt / CreatedBy: filled by DbRepository&lt;E&gt;.Insert.
    /// - UpdatedAt / UpdatedBy: filled by DbRepository&lt;E&gt;.Update (null until the first update).
    /// The constraint "where E : class, IDbEntity" lets DbRepository&lt;E&gt; use these properties
    /// without knowing the concrete entity.
    /// </summary>
    public interface IDbEntity
    {
        #region Primary key
        /// <summary>Primary key of the row. Only an entity's own key is named "Id": references are named XxxId.</summary>
        int Id { get; set; }
        #endregion

        #region Audit
        /// <summary>Date of the insertion (required).</summary>
        DateTime CreatedAt { get; set; }
        /// <summary>User who inserted the row (required).</summary>
        string CreatedBy { get; set; }

        /// <summary>Date of the last update, null if the row was never updated.</summary>
        DateTime? UpdatedAt { get; set; }
        /// <summary>User who made the last update, null if the row was never updated.</summary>
        string? UpdatedBy { get; set; }
        #endregion
    }
}
