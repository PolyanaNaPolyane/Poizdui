import { Injectable } from '@angular/core';
import jsPDF from 'jspdf';
import html2canvas from 'html2canvas';

@Injectable({ providedIn: 'root' })
export class TicketPdfService {
  async downloadFromElement(
    elementId: string,
    fileName: string,
    hideSelector?: string,
  ): Promise<void> {
    const el = document.getElementById(elementId);
    if (!el) return;

    const clone = el.cloneNode(true) as HTMLElement;
    if (hideSelector) {
      const target = clone.querySelector(hideSelector) as HTMLElement | null;
      if (target) target.style.display = 'none';
    }
    clone.style.position = 'fixed';
    clone.style.left = '-9999px';
    clone.style.top = '0';
    clone.style.width = `${el.offsetWidth}px`;
    document.body.appendChild(clone);

    try {
      const scale = 2;
      const canvas = await html2canvas(clone, { scale, useCORS: true, backgroundColor: '#ffffff' });
      const imgData = canvas.toDataURL('image/png');

      const a4W = 210;
      const margin = 15;
      const pxToMm = 25.4 / 96;
      const naturalW = (canvas.width / scale) * pxToMm;
      const naturalH = (canvas.height / scale) * pxToMm;
      const renderW = Math.min(a4W - margin * 2, naturalW);
      const renderH = (naturalH / naturalW) * renderW;

      const doc = new jsPDF({ orientation: 'portrait', unit: 'mm', format: 'a4' });
      doc.addImage(imgData, 'PNG', (a4W - renderW) / 2, margin, renderW, renderH);
      doc.save(fileName);
    } finally {
      document.body.removeChild(clone);
    }
  }
}
