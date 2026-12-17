import { useEffect, useRef, useState } from 'react'
import { Document, Page, pdfjs } from 'react-pdf'
import { ChevronLeft, ChevronRight, Download } from 'lucide-react'
import workerUrl from 'pdfjs-dist/build/pdf.worker.min.mjs?url'
import 'react-pdf/dist/Page/TextLayer.css'
import type { Item } from './api'

pdfjs.GlobalWorkerOptions.workerSrc = workerUrl

export function Viewer({item, suggest}: {item: Item, suggest: (text: string) => void}) {
  const url = '/api/documents/' + item.id + '/file'
  if (!/\.pdf$/i.test(item.filename)) {
    return <section className="viewer empty" aria-label="Dokumentdatei">
      <p>Für diesen Dateityp ist keine Vorschau verfügbar.</p>
      <a download={item.filename} href={url}><Download/>Datei herunterladen</a>
    </section>
  }
  return <PdfViewer url={url} item={item} suggest={suggest}/>
}

function PdfViewer({url, item, suggest}: {url: string, item: Item, suggest: (text: string) => void}) {
  const frame = useRef<HTMLDivElement>(null)
  const [width, setWidth] = useState(600)
  const [pages, setPages] = useState(0)
  const [page, setPage] = useState(1)
  const [zoom, setZoom] = useState(1)

  useEffect(() => {
    const element = frame.current!
    const observer = new ResizeObserver(([entry]) => {
      if (entry.contentRect.width > 0) setWidth(entry.contentRect.width)
    })
    observer.observe(element)
    return () => observer.disconnect()
  }, [])

  return <section className="viewer" aria-label="PDF-Vorschau">
    <div className="toolbar">
      <button aria-label="Vorige Seite" disabled={page <= 1} onClick={() => setPage(page - 1)}><ChevronLeft/></button>
      <span aria-live="polite">{pages ? page + ' / ' + pages : 'PDF'}</span>
      <button aria-label="Nächste Seite" disabled={page >= pages} onClick={() => setPage(page + 1)}><ChevronRight/></button>
      <select aria-label="Zoom" value={zoom} onChange={e => setZoom(Number(e.target.value))}>
        {[0.75, 1, 1.25, 1.5, 2].map(value => <option key={value} value={value}>{value * 100} %</option>)}
      </select>
      <a aria-label="PDF herunterladen" download={item.filename} href={url}><Download/></a>
    </div>
    <div className="paper" ref={frame}>
      <Document file={url} onLoadSuccess={async pdf => {
        setPages(pdf.numPages)
        if (item.title) return
        try {
          const content = await (await pdf.getPage(1)).getTextContent()
          const line = content.items.flatMap(part => 'str' in part ? [part.str.trim()] : [])
            .find(s => s.length <= 110 && /\p{L}{4}/u.test(s) && !/https?:|@/.test(s))
          if (line) suggest(line)
        } catch { /* The filename suggestion remains available for scans. */ }
      }} loading="PDF wird geöffnet …" error="Dieses PDF konnte nicht geöffnet werden.">
        <Page pageNumber={page} width={Math.max(1, Math.round(width * zoom))}
          renderAnnotationLayer={false} loading="Seite wird geladen …" />
      </Document>
    </div>
  </section>
}
