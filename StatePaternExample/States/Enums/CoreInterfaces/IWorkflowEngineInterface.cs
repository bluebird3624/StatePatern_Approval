using StatePaternExample.States.Enums.DocumentTyepes;
using System.Net.NetworkInformation;
using System.Reflection.Metadata;

namespace StatePaternExample.States.Enums.CoreInterfaces
{
	public interface IWorkflowEngineInterface
	{

		object CreateState(object document);
	}

	public class WorkflowEngine : IWorkflowEngineInterface
	{
		private static readonly Dictionary<(Type documentType, Enum status), Type> _stateMap = new Dictionary<(Type, Enum), Type>();
		private static readonly Dictionary<document_types_enum, Type> _map = new();
		private readonly IServiceProvider _provider;

		public WorkflowEngine(IServiceProvider provider)
		{
			_provider = provider;
			RegisterAllStates();
			LoadAllDefinitions();
		}

		public object CreateState(object document)
		{
			var documentType = document.GetType();
			var interfaces = documentType.GetInterfaces();

			var approvalInterface = interfaces.FirstOrDefault(
				i => i.IsGenericType &&	
				i.GetGenericTypeDefinition() == typeof(IApprovalDocumentInterface<,>)
			);

			if (approvalInterface == null)
				return null;//error that document does not implement IApprovalDocumentInterface

			var genericArguments = approvalInterface.GetGenericArguments();
			Type documentDefinitionType = genericArguments[0];
			var statusType = genericArguments[1];

			dynamic dyTypedDocument = document;
			//dynamic dyTypedDocument2 = approvalInterface.GetProperty("CurrentStatus")?.GetValue(document);

			Enum curent_doc_status = dyTypedDocument.CurrentStatus;
			Enum doc_type = dyTypedDocument.documentType;

			var key = (documentDefinitionType, curent_doc_status);

			if (!_stateMap.TryGetValue(key, out Type concreteStateType))
				throw new InvalidOperationException($"No state registered for {documentType.Name} with status {curent_doc_status}");

			//return Activator.CreateInstance(concreteStateType);
			return _provider.GetRequiredService(concreteStateType);

		}

		public static void RegisterAllStates()
		{
			var allStateTypes = AppDomain.CurrentDomain.GetAssemblies()
				.SelectMany(a => a.GetTypes())
				.Where(t => !t.IsAbstract)
				.Where(t => t.GetInterfaces()
							 .Any(i => i.IsGenericType &&
									   i.GetGenericTypeDefinition() == typeof(IStateInterFaceInterface<,>)));

			foreach (var type in allStateTypes)
			{
				dynamic instance = Activator.CreateInstance(type);
				Enum status = instance.Status;

				var stateInterface = type.GetInterfaces()
					.First(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IStateInterFaceInterface<,>));

				Type documentType = stateInterface.GetGenericArguments()[0];

				var key = (documentType, status);

				if (!_stateMap.ContainsKey(key))
				{
					_stateMap.Add(key, type);
				}
			}
		}

		private static void LoadAllDefinitions()
		{
			var definitionTypes = AppDomain.CurrentDomain.GetAssemblies()
				.SelectMany(a => a.GetTypes())
				.Where(t =>
					!t.IsAbstract &&
					t.GetInterfaces().Any(i =>
						i.IsGenericType &&
						i.GetGenericTypeDefinition() == typeof(IDocumentTypeDefinitionInterface<>)
					));

			foreach (var type in definitionTypes)
			{
				dynamic instance = Activator.CreateInstance(type);
				document_types_enum docType = instance.Type;

				if (!_map.ContainsKey(docType))
					_map.Add(docType, type);
			}
		}

		public static Type GetDefinitionType(document_types_enum docType)
			=> _map.TryGetValue(docType, out var type) ? type : null;

		public static Type GetStatusEnumFromDefinition(Type definitionType)
		{
			if (definitionType == null)
				return null;

			var interfaceType = definitionType.GetInterfaces()
				.FirstOrDefault(i =>
					i.IsGenericType &&
					i.GetGenericTypeDefinition() == typeof(IDocumentTypeDefinitionInterface<>));

			return interfaceType?.GetGenericArguments()[0]; // returns the enum type
		}

		public static IEnumerable<Enum> GetAllStatusesForDocumentType(document_types_enum docType)
		{
			var definitionType = GetDefinitionType(docType);
			var statusEnumType = GetStatusEnumFromDefinition(definitionType);

			if (statusEnumType == null)
				return Enumerable.Empty<Enum>();

			return Enum.GetValues(statusEnumType).Cast<Enum>();
		}

	}
}
