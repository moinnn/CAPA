public enum NonConformityStatus
{
    /// <summary>
    /// Incident has just been reported.
    /// </summary>
    New = 1,

    /// <summary>
    /// Initial actions are being taken to isolate the nonconforming material/product.
    /// </summary>
    Containment = 2,

    /// <summary>
    /// The root cause analysis (RCA) is being performed.
    /// </summary>
    Investigation = 3,

    /// <summary>
    /// RCA is complete; corrective and preventive actions (CAPA) are being defined.
    /// </summary>
    ActionPlanning = 4,

    /// <summary>
    /// Actions are complete and awaiting QA Manager review for effectiveness.
    /// </summary>
    Verification = 5,

    /// <summary>
    /// The incident is officially closed and the CAPA process is complete.
    /// </summary>
    Closed = 6,

    InvestigationComplete = 7,

    /// <summary>
    /// The incident was determined to be invalid or withdrawn.
    /// </summary>
    Canceled = 99


}
