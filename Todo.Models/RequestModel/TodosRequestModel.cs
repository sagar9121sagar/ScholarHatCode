namespace Todo.Models.RequestModel
{
    public class TodosRequestModel
    {
        /*    ***** This is how rthe data is shared between applications.
         *              API
         *          ^           |
         * request  |           |   Responce model 
         * model    |           |
         *          |          \ /
         */
        public int Id { get; set; }
    }
}
