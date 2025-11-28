using StatePaternExample.States.Enums.CoreInterfaces;
using StatePaternExample.States.Enums.DocumentTyepes;
using StatePaternExample.States.Enums.DocumentTypeDefinitions;
using StatePaternExample.States.Enums.Statuses;
using System.Net.NetworkInformation;

namespace StatePaternExample.States.Enums.CoreInterfaces
{
	public interface IStateInterFaceInterface<TDocumentDefinition,TStatuses> : IApprovalMethodsInterface
		where TStatuses : Enum
		where TDocumentDefinition : IDocumentTypeDefinitionInterface<TStatuses>
	{
		TStatuses Status { get; }
	}

	public class OpenStatus : IStateInterFaceInterface<LeaveDocumentDefinition, leave_status_enum>
	{
		public leave_status_enum Status => leave_status_enum.draft;

		public void Approve()
		{
			Console.WriteLine("The document has been approved from OpenStatus.");
		}

		public void Reject()
		{
			Console.WriteLine("The document has been rejected from OpenStatus.");
		}

		public void Submit()
		{
			Console.WriteLine("The document has been submitted from OpenStatus.");
		}
	}
}

namespace StatePaternExample.States.Enums.CoreInterfaces2
{
	public class OpenStatus : IStateInterFaceInterface<PettyCashDocumentDefinition, leave_status_enum>
	{
		public leave_status_enum Status => leave_status_enum.draft;

		public void Approve()
		{
			Console.WriteLine("The document has been approved from OpenStatus Pettycash.");
		}

		public void Reject()
		{
			Console.WriteLine("The document has been rejected from OpenStatus.");
		}

		public void Submit()
		{
			Console.WriteLine("The document has been submitted from OpenStatus. Pettycash.");
		}
	}
}
