namespace MDM.BVCR.Dto.Authorize.Permissions
{
    public static class Permissions
    {
        public static List<string> GeneratePermissionsForModule(string module)
        {
            return
            [
                $"{module}.View",
                $"{module}.Add",
                $"{module}.Edit",
                $"{module}.Delete",
            ];
        }
    }
}
