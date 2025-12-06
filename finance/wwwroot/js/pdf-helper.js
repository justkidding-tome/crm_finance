// PDF Helper for generating PDFs from HTML content

// Generate PDF from HTML element
window.generatePDFFromElement = function (elementId, fileName) {
    const element = document.getElementById(elementId);
    if (!element) {
        console.error('Element not found:', elementId);
        return false;
    }

    try {
        const opt = {
            margin: [10, 10, 10, 10],
            filename: fileName,
            image: { type: 'jpeg', quality: 0.98 },
            html2canvas: { scale: 2, backgroundColor: '#ffffff' },
            jsPDF: { orientation: 'portrait', unit: 'mm', format: 'a4', compress: true }
        };

        html2pdf().set(opt).from(element).save();
        return true;
    } catch (error) {
        console.error('Error generating PDF:', error);
        return false;
    }
};

// Generate PDF from HTML content string
window.generatePDFFromContent = function (fileName, content) {
    try {
        const element = document.createElement('div');
        element.innerHTML = content;
        element.style.padding = '20px';
        element.style.backgroundColor = 'white';

        const opt = {
            margin: [10, 10, 10, 10],
            filename: fileName,
            image: { type: 'jpeg', quality: 0.98 },
            html2canvas: { scale: 2, backgroundColor: '#ffffff' },
            jsPDF: { orientation: 'portrait', unit: 'mm', format: 'a4', compress: true }
        };

        html2pdf().set(opt).from(element).save();
        return true;
    } catch (error) {
        console.error('Error generating PDF:', error);
        return false;
    }
};

// Download PDF from bytes
window.downloadPdfFromBytes = function (fileName, bytes) {
    const blob = new Blob([bytes], { type: 'application/pdf' });
    const url = window.URL.createObjectURL(blob);
    
    const link = document.createElement('a');
    link.href = url;
    link.download = fileName;
    document.body.appendChild(link);
    link.click();
    
    document.body.removeChild(link);
    window.URL.revokeObjectURL(url);
};

// Print element using browser print dialog
window.printElement = function (elementId) {
    const element = document.getElementById(elementId);
    if (!element) {
        console.error('Element not found:', elementId);
        return false;
    }

    try {
        // Clone the element to avoid modifying the original
        const clone = element.cloneNode(true);
        
        // Create a temporary container
        const tempContainer = document.createElement('div');
        tempContainer.id = 'print-container-temp';
        tempContainer.style.display = 'none';
        tempContainer.appendChild(clone);
        document.body.appendChild(tempContainer);

        // Add print styles to the cloned content
        const style = document.createElement('style');
        style.textContent = `
            @media print {
                body * { display: none; }
                #print-container-temp { display: block !important; }
                #print-container-temp * { display: revert; }
            }
        `;
        document.head.appendChild(style);

        // Trigger print dialog
        setTimeout(() => {
            window.print();
            
            // Cleanup after print dialog closes
            setTimeout(() => {
                document.body.removeChild(tempContainer);
                document.head.removeChild(style);
            }, 100);
        }, 100);

        return true;
    } catch (error) {
        console.error('Error printing element:', error);
        return false;
    }
};

// Alternative print method using window.print() directly
window.printDashboard = function () {
    try {
        window.print();
        return true;
    } catch (error) {
        console.error('Error printing:', error);
        return false;
    }
};

// Fallback: Download as text file
window.downloadAsText = function (fileName, content) {
    const blob = new Blob([content], { type: 'text/plain' });
    const url = window.URL.createObjectURL(blob);
    
    const link = document.createElement('a');
    link.href = url;
    link.download = fileName.replace('.pdf', '.txt');
    document.body.appendChild(link);
    link.click();
    
    document.body.removeChild(link);
    window.URL.revokeObjectURL(url);
};
