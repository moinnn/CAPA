namespace CAPA.Service
{
    /// <summary>
    /// Exception thrown when a workflow rule or prerequisite is violated.
    /// </summary>
    public class WorkflowException : Exception
    {
        public WorkflowException() { }

        public WorkflowException(string message) : base(message) { }

        public WorkflowException(string message, Exception innerException) : base(message, innerException) { }
    }
}
