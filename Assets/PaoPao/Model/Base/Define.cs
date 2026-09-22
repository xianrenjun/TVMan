namespace PaoPao
{
    public static class Define
    {
#if UNITY_EDITOR && !ASYNC
        /// <summary>
        /// 是否下载bundle
        /// </summary>
        public static bool IsAsync => AppSetting.Instance.IsAsync;
#else
        public static bool IsAsync = true;
#endif

#if UNITY_EDITOR
        public static bool IsEditorMode = true;
#else
		public static bool IsEditorMode = false;
#endif
#if UNITY_ANDROID || UNITY_IOS
        public static bool IsNative = true;
#else
        public static bool IsNative = false;
#endif

#if DEVELOPMENT_BUILD
		public static bool IsDevelopmentBuild = true;
#else
        public static bool IsDevelopmentBuild = false;
#endif

#if WEIXINMINIGAME
        public static bool IsMiniGame = true;
#else
        public static bool IsMiniGame = false;
#endif
        public static string appVersion = "202410252020";

    }
}