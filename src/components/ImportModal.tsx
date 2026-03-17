import { useState } from 'react';
import { useAppStore } from '../hooks/useAppStore';
import { Button } from './ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from './ui/card';
import { Label } from './ui/label';
import { Alert, AlertDescription } from './ui/alert';
import { Tabs, TabsContent, TabsList, TabsTrigger } from './ui/tabs';
import { Upload, Download, FileText, CheckCircle, X } from 'lucide-react';
import { toast } from 'sonner@2.0.3';

interface ImportModalProps {
  onClose: () => void;
}

export function ImportModal({ onClose }: ImportModalProps) {
  const { tickets, ticketTypes, actions } = useAppStore('tickets', 'ticketTypes');
  const [importing, setImporting] = useState(false);
  const [importResult, setImportResult] = useState<{ success: number; failed: number; errors: string[] } | null>(null);

  const handleExportTicketTypes = () => {
    const data = JSON.stringify(ticketTypes, null, 2);
    downloadFile(data, 'ticket-types.json', 'application/json');
    toast.success('Ticket types exported');
  };

  const handleExportTickets = () => {
    const data = JSON.stringify(tickets, null, 2);
    downloadFile(data, 'tickets.json', 'application/json');
    toast.success('Tickets exported');
  };

  const downloadFile = (content: string, filename: string, mimeType: string) => {
    const blob = new Blob([content], { type: mimeType });
    const url = URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = filename;
    a.click();
    URL.revokeObjectURL(url);
  };

  const handleImportTicketTypes = async (e: React.ChangeEvent<HTMLInputElement>) => {
    const file = e.target.files?.[0];
    if (!file) return;

    setImporting(true);
    try {
      const text = await file.text();
      const data = JSON.parse(text);
      const items = Array.isArray(data) ? data : [data];
      let success = 0;
      let failed = 0;
      const errors: string[] = [];

      for (const item of items) {
        const result = await actions.createTicketType({
          name: item.name || item.typeName || '',
          description: item.description || '',
          fields: item.fields || [],
          howTo: item.howTo || item.howToGuide || '',
        });
        if (result.success) success++;
        else { failed++; errors.push(result.error.message); }
      }

      setImportResult({ success, failed, errors });
      toast.success(`Imported ${success} ticket types`);
    } catch (error) {
      toast.error('Failed to parse import file');
    } finally {
      setImporting(false);
    }
  };

  return (
    <div className="fixed inset-0 bg-black/50 z-50 flex items-center justify-center p-4">
      <Card className="w-full max-w-2xl">
        <CardHeader>
          <div className="flex items-center justify-between">
            <div>
              <CardTitle>Import / Export</CardTitle>
              <CardDescription>Manage your data imports and exports</CardDescription>
            </div>
            <Button variant="ghost" size="sm" onClick={onClose}>
              <X className="size-4" />
            </Button>
          </div>
        </CardHeader>
        <CardContent>
          <Tabs defaultValue="export">
            <TabsList>
              <TabsTrigger value="export">
                <Download className="size-4 mr-2" />
                Export
              </TabsTrigger>
              <TabsTrigger value="import">
                <Upload className="size-4 mr-2" />
                Import
              </TabsTrigger>
            </TabsList>

            <TabsContent value="export" className="space-y-4 mt-4">
              <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                <Card>
                  <CardContent className="pt-6 space-y-3">
                    <FileText className="size-8 text-blue-500" />
                    <h4>Ticket Types</h4>
                    <p className="text-sm text-muted-foreground">
                      Export {ticketTypes.length} ticket type definitions
                    </p>
                    <Button size="sm" onClick={handleExportTicketTypes}>
                      <Download className="size-4 mr-2" />
                      Export JSON
                    </Button>
                  </CardContent>
                </Card>
                <Card>
                  <CardContent className="pt-6 space-y-3">
                    <FileText className="size-8 text-green-500" />
                    <h4>Tickets</h4>
                    <p className="text-sm text-muted-foreground">
                      Export {tickets.length} tickets with comments
                    </p>
                    <Button size="sm" onClick={handleExportTickets}>
                      <Download className="size-4 mr-2" />
                      Export JSON
                    </Button>
                  </CardContent>
                </Card>
              </div>
            </TabsContent>

            <TabsContent value="import" className="space-y-4 mt-4">
              <div className="space-y-4">
                <div className="space-y-2">
                  <Label>Import Ticket Types (JSON)</Label>
                  <input
                    type="file"
                    accept=".json"
                    onChange={handleImportTicketTypes}
                    disabled={importing}
                    className="block w-full text-sm text-muted-foreground file:mr-4 file:py-2 file:px-4 file:rounded-md file:border-0 file:text-sm file:bg-primary file:text-primary-foreground hover:file:bg-primary/90"
                  />
                </div>

                {importResult && (
                  <Alert className={importResult.failed === 0 ? 'bg-green-50 border-green-200' : 'bg-yellow-50 border-yellow-200'}>
                    <CheckCircle className="size-4" />
                    <AlertDescription>
                      <p>Imported: {importResult.success} | Failed: {importResult.failed}</p>
                      {importResult.errors.length > 0 && (
                        <ul className="text-xs mt-1 list-disc pl-4">
                          {importResult.errors.slice(0, 5).map((err, i) => (
                            <li key={i}>{err}</li>
                          ))}
                        </ul>
                      )}
                    </AlertDescription>
                  </Alert>
                )}
              </div>
            </TabsContent>
          </Tabs>
        </CardContent>
      </Card>
    </div>
  );
}
