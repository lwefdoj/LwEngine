using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Windowing.GraphicsLibraryFramework;


namespace LwEngine
{
    public class Engine : GameWindow
    {
        
        public Engine(int width, int height, string title) : base(GameWindowSettings.Default,
            new NativeWindowSettings() { Size = (width, height), Title = title }) // Width, Height, Title을 받아서 그거로 생성하는거 같음
        {
            
        }
        
        protected override void OnUpdateFrame(FrameEventArgs e)
        {
            base.OnUpdateFrame(e); // 아마 렌더링 하는거
        }

        protected override void OnLoad()
        {
            base.OnLoad();
            GL.ClearColor(0.2f, 0.3f, 0.3f, 1.0f); // 색깔 초기화
        }
        
        protected override void OnRenderFrame(FrameEventArgs e)
        {
            base.OnRenderFrame(e);
        
            GL.Clear(ClearBufferMask.ColorBufferBit); // 색깔 정한거 그리기
        
            //Code goes here.
        
            SwapBuffers(); // OpenGL은 화면에 보여주는 버퍼와 그리고 있는 버퍼가 있는데 다 그리면 그 버퍼를 바꿔서 한다는거 같음
        }
        
        protected override void OnFramebufferResize(FramebufferResizeEventArgs e)
        {
            base.OnFramebufferResize(e);

            GL.Viewport(0, 0, e.Width, e.Height); // 화면 사이즈 바꾸면 반영
        }
    }
}

