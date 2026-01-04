namespace MonShop.Helpers
{
    public static class SessionHelper
    {
        private const string CartSessionKey = "CartSessionId";

        public static string GetOrCreateSessionId(HttpContext context)
        {
            // Essayer de récupérer l'ID depuis le cookie
            string sessionId = context.Request.Cookies[CartSessionKey];

            if (string.IsNullOrEmpty(sessionId))
            {
                // Créer un nouvel ID unique
                sessionId = Guid.NewGuid().ToString();

                // Sauvegarder dans un cookie qui expire dans 30 jours
                context.Response.Cookies.Append(CartSessionKey, sessionId, new CookieOptions
                {
                    Expires = DateTimeOffset.Now.AddDays(30),
                    HttpOnly = true,
                    IsEssential = true
                });
            }

            return sessionId;
        }
    }
}