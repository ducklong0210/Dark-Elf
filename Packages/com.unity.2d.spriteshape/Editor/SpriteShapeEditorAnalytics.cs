namespace UnityEditor.U2D
{
    internal class SpriteShapeEditorAnalytics : ScriptableSingleton<SpriteShapeEditorAnalytics>
    {
        private SpriteShapeAnalytics m_Analytics;

        internal SpriteShapeAnalyticsEvents eventBus => analytics.eventBus;

        private SpriteShapeAnalytics analytics
        {
            get
            {
                if (m_Analytics == null)
                    m_Analytics = new SpriteShapeAnalytics(new SpriteShapeUnityAnalyticsStorage());

                return m_Analytics;
            }
        }
    }
}