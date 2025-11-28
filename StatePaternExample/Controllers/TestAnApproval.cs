using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StatePaternExample.DBMa.Models;
using StatePaternExample.States.Enums.CoreInterfaces;
using StatePaternExample.States.Enums.DocumentTyepes;
using StatePaternExample.States.Enums.Statuses;

namespace StatePaternExample.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class TestAnApproval : ControllerBase
	{
		private readonly IWorkflowEngineInterface _workflowEngine;
		public TestAnApproval(IWorkflowEngineInterface workflowEngine)
		{
			_workflowEngine = workflowEngine;
		}

		[HttpGet("TestAnApproval")]
		public IActionResult Get()
		{
			Leave doc = new Leave
			{
				Id = Guid.NewGuid(),
				CurrentStatus = leave_status_enum.draft
			};

			var state = (IApprovalMethodsInterface)_workflowEngine.CreateState(doc);

			state.Submit();

			return Ok("State Pattern Example is running.");
		}

		[HttpGet("GetApprovalStatuses")]
		public IActionResult GetStat()
		{
			var typ = document_types_enum.leave;

			var retrived_enums = WorkflowEngine.GetAllStatusesForDocumentType(typ);

			var res = retrived_enums.Select(e => e.ToString()).ToList();

			return Ok(res);
		}
	}
}
