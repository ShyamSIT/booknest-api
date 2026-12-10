namespace BookNest.Domain.Common.Config
{
    public class GoogleAuthConfig
    {
        /// <summary>
        /// OAuth client ID registered with Google. Only ID tokens issued for this audience are accepted.
        /// </summary>
        public string? ClientId { get; set; }
    }
}
