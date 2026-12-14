using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KeePassWinHello
{
    internal sealed class WinHelloProviderForegroundDecorator : IAuthProvider
    {
        private readonly IAuthProvider _winHelloProvider;
        private readonly UIContextManager _uiContextManager;

        public WinHelloProviderForegroundDecorator(
            IAuthProvider provider,
            UIContextManager uiContextManager)
        {
            if (provider == null)
                throw new ArgumentNullException("provider");

            if (uiContextManager == null)
                throw new ArgumentNullException("uiContextManager");

            _winHelloProvider = provider;
            _uiContextManager = uiContextManager;
        }

        public AuthCacheType CurrentCacheType
        {
            get
            {
                return _winHelloProvider.CurrentCacheType;
            }
        }

        public void ClaimCurrentCacheType(AuthCacheType newType)
        {
            _winHelloProvider.ClaimCurrentCacheType(newType);
        }

        public byte[] Encrypt(byte[] data)
        {
            return _winHelloProvider.Encrypt(data);
        }

        // Two complementary ways to keep the Windows Hello prompt on top:
        // 1. activate the KeePass window that owns the prompt before it appears (cuprum-72 fork);
        // 2. watch for the prompt window by class and force it to the foreground (MJRT fork).
        //    The dialog title is localized ("Безопасность Windows", "Windows-Sicherheit"...),
        //    so only the window class is matched.
        public byte[] PromptToDecrypt(byte[] data)
        {
            ActivateCurrentParentWindowSafe();

            using (var tokenSource = new CancellationTokenSource())
            {
                Win32Window.AllowAllSetForeground();
                var existingDialogs = Win32Window.FindAll(PromptWindowClass);
                Task.Factory.StartNew(() => MakePromptWindowForegroundSafe(existingDialogs), tokenSource.Token);

                byte[] result;
                try
                {
                    result = _winHelloProvider.PromptToDecrypt(data);
                }
                catch
                {
                    tokenSource.Cancel();
                    throw;
                }

                QueueKeePassMainWindowActivationSafe();
                return result;
            }
        }

#if DEBUG
        // The dummy provider shows a message box with this fixed title
        private const string PromptWindowClass = null;
        private const string PromptWindowTitle = "Windows Security";
#else
        private const string PromptWindowClass = "Credential Dialog Xaml Host";
        private const string PromptWindowTitle = null;
#endif

        private static void MakePromptWindowForegroundSafe(ICollection<IntPtr> existingDialogs)
        {
            try
            {
                var win = Win32Window.FindNew(PromptWindowClass, PromptWindowTitle, existingDialogs, 2000);
                if (win != null)
                    win.EnsureForeground();
            }
            catch (Exception ex)
            {
                Debug.Fail(ex.Message);
            }
        }

        private void ActivateCurrentParentWindowSafe()
        {
            try
            {
                UIContext context =
                    _uiContextManager.CurrentContext;

                Form parentForm =
                    context != null
                        ? context.ParentWindow as Form
                        : null;

                if (parentForm == null ||
                    parentForm.IsDisposed ||
                    !parentForm.IsHandleCreated ||
                    !parentForm.Visible)
                {
                    return;
                }

                parentForm.BringToFront();
                parentForm.Activate();
            }
            catch (Exception ex)
            {
                Debug.Fail(ex.Message);
            }
        }

        private void QueueKeePassMainWindowActivationSafe()
        {
            try
            {
                Form mainWindow =
                    _uiContextManager.MainWindow;

                if (mainWindow == null ||
                    mainWindow.IsDisposed ||
                    !mainWindow.IsHandleCreated)
                {
                    return;
                }

                mainWindow.BeginInvoke(
                    (MethodInvoker)delegate
                    {
                        try
                        {
                            if (mainWindow.IsDisposed ||
                                !mainWindow.IsHandleCreated ||
                                !mainWindow.Visible ||
                                mainWindow.WindowState ==
                                    FormWindowState.Minimized)
                            {
                                return;
                            }

                            mainWindow.BringToFront();
                            mainWindow.Activate();
                        }
                        catch (Exception ex)
                        {
                            Debug.Fail(ex.Message);
                        }
                    });
            }
            catch (InvalidOperationException ex)
            {
                Debug.Fail(ex.Message);
            }
            catch (Exception ex)
            {
                Debug.Fail(ex.Message);
            }
        }
    }
}
