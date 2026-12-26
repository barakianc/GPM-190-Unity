namespace ECC.GPM190.Starter
{
    public static class JumpTimingWindow
    {
        public static bool IsAvailable(float now, float lastGroundedAt, float jumpPressedAt, float coyoteTime, float bufferTime)
        {
            return now - lastGroundedAt <= coyoteTime && now - jumpPressedAt <= bufferTime;
        }
    }
}