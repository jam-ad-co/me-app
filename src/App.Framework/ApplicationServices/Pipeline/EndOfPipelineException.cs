namespace App.Framework.ApplicationServices.Pipeline
{
    public class EndOfPipelineException : Exception
    {
        public EndOfPipelineException() : base("Next pipe dose not exists.")
        {
        }
    }
}
