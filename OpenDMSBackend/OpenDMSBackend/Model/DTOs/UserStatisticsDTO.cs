namespace OpenDMSBackend.Core.Model.DTOs
{
    /// <summary>Data transfer object for the figures which the dashboard shows to a user about what they can access.</summary>
    public class UserStatisticsDTO
    {
        /// <summary>The amount of documents the user is allowed to view. Deleted documents and outdated versions are not counted.</summary>
        public int AmountOfAccessibleDocuments { get; set; }

        /// <summary>The amount of storage-locations the user is allowed to view.</summary>
        public int AmountOfAccessibleStorageLocations { get; set; }

        /// <summary>The amount of storage-locations the user is an owner of.</summary>
        public int AmountOfOwnedStorageLocations { get; set; }

        /// <summary>Initializes a new instance of <see cref="UserStatisticsDTO"/>.</summary>
        /// <param name="amountOfAccessibleDocuments">The amount of documents the user is allowed to view.</param>
        /// <param name="amountOfAccessibleStorageLocations">The amount of storage-locations the user is allowed to view.</param>
        /// <param name="amountOfOwnedStorageLocations">The amount of storage-locations the user is an owner of.</param>
        public UserStatisticsDTO(int amountOfAccessibleDocuments, int amountOfAccessibleStorageLocations, int amountOfOwnedStorageLocations)
        {
            this.AmountOfAccessibleDocuments = amountOfAccessibleDocuments;
            this.AmountOfAccessibleStorageLocations = amountOfAccessibleStorageLocations;
            this.AmountOfOwnedStorageLocations = amountOfOwnedStorageLocations;
        }
    }
}
