using System;


namespace QRScanner.Core
{

    public class QRScanner
    {
        // Event triggered when a complete barcode is registered
        public event Action<string> OnQRScanned;
    
        private string _scannedBuffer = "";

        /// <summary>
        /// Call this method every frame with the current input string.
        /// </summary>
        public void ProcessInput(string inputString)
        {
            if (string.IsNullOrEmpty(inputString)) return;

            foreach (char c in inputString)
            {
                // Hardware scanners typically send a Return (\r) or Newline (\n) at the end of the scan.
                if (c == '\n' || c == '\r')
                {
                    if (!string.IsNullOrEmpty(_scannedBuffer))
                    {
                        // Fire the event with the complete barcode
                        OnQRScanned?.Invoke(_scannedBuffer);
                    
                        // Clear the buffer for the next scan
                        _scannedBuffer = ""; 
                    }
                }
                else
                {
                    _scannedBuffer += c;
                }
            }
        }

        /// <summary>
        /// Clears the current buffer. Useful if you need to manually cancel a scan process.
        /// </summary>
        public void ClearBuffer()
        {
            _scannedBuffer = "";
        }
    }
}