using OpenDMSBackend.Core.Model.DTOs;
using System.Collections.Generic;
using System.Linq;

namespace OpenDMSBackend.Core.Model.BusinessTypes
{
    public class Folder : IFolder
    {
        public string Id { get; set; }
        public ISet<IContainee> Content { get; set; } = new HashSet<IContainee>();
        public string Name { get; set; }
        public bool IsSoftDeleted { get; set; }

        /// <summary>Initializes a new instance of <see cref="Folder"/>.</summary>
        /// <param name="id">The unique identifier of the folder.</param>
        /// <param name="name">The name of the folder.</param>
        /// <param name="isSoftDeleted">Whether the folder is soft-deleted.</param>
        public Folder(string id, string name, bool isSoftDeleted)
        {
            this.Id = id;
            this.Name = name;
            this.IsSoftDeleted = isSoftDeleted;
        }

        /// <inheritdoc />
        public void Accept(IContainerVisitor containee)
        {
            containee.Handle(this);
        }

        /// <inheritdoc />
        public T Accept<T>(IContainerVisitor<T> containee)
        {
            return containee.Handle(this);
        }

        /// <inheritdoc />
        public void Accept(IContaineeVisitor containee)
        {
            containee.Handle(this);
        }

        /// <inheritdoc />
        public T Accept<T>(IContaineeVisitor<T> containee)
        {
            return containee.Handle(this);
        }

        /// <summary>Converts this instance to its DTO representation.</summary>
        /// <returns>A <see cref="FolderDTO"/> containing folder id, name, and the ids of the children which are not deleted.</returns>
        public FolderDTO ToDTO()
        {
            return new FolderDTO(this.Id, this.Name, this.Content.OfType<Folder>().Where(folder => !folder.IsSoftDeleted).Select(folder => folder.Id), this.Content.OfType<Document>().Where(document => !document.IsSoftDeleted && !document.IsHardDeleted).Select(document => document.Id));
        }
    }
}
