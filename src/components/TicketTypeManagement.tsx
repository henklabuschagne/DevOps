import { useState } from 'react';
import { Button } from './ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from './ui/card';
import { Badge } from './ui/badge';
import { Dialog, DialogContent, DialogDescription, DialogHeader, DialogTitle, DialogTrigger } from './ui/dialog';
import { Label } from './ui/label';
import { Input } from './ui/input';
import { Textarea } from './ui/textarea';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from './ui/select';
import { useAppStore } from '../hooks/useAppStore';
import { Plus, Edit2, Trash2, FileText, Loader2 } from 'lucide-react';
import { toast } from 'sonner@2.0.3';
import type { TicketField } from '../types';

export function TicketTypeManagement() {
  const { ticketTypes, actions } = useAppStore('ticketTypes');
  const [editingTypeId, setEditingTypeId] = useState<string | null>(null);
  const [isDialogOpen, setIsDialogOpen] = useState(false);
  const [saving, setSaving] = useState(false);
  const [deletingIds, setDeletingIds] = useState<Set<string>>(new Set());

  // Form state
  const [typeName, setTypeName] = useState('');
  const [typeDescription, setTypeDescription] = useState('');
  const [typeFields, setTypeFields] = useState<TicketField[]>([]);
  const [howToGuide, setHowToGuide] = useState('');

  const handleCreateNew = () => {
    setEditingTypeId(null);
    setTypeName('');
    setTypeDescription('');
    setTypeFields([]);
    setHowToGuide('');
    setIsDialogOpen(true);
  };

  const handleEdit = (type: typeof ticketTypes[0]) => {
    setEditingTypeId(type.id);
    setTypeName(type.name);
    setTypeDescription(type.description);
    setTypeFields([...type.fields]);
    setHowToGuide(type.howTo);
    setIsDialogOpen(true);
  };

  const handleDelete = async (typeId: string) => {
    if (!confirm('Are you sure you want to delete this ticket type?')) return;
    setDeletingIds(prev => new Set(prev).add(typeId));
    const result = await actions.deleteTicketType(typeId);
    setDeletingIds(prev => { const next = new Set(prev); next.delete(typeId); return next; });
    if (result.success) toast.success('Ticket type deleted');
    else toast.error(result.error.message);
  };

  const handleSave = async () => {
    if (!typeName || !typeDescription) {
      toast.error('Please fill in ticket type name and description');
      return;
    }

    setSaving(true);
    let result;
    if (editingTypeId) {
      result = await actions.updateTicketType(editingTypeId, {
        name: typeName,
        description: typeDescription,
        fields: typeFields,
        howTo: howToGuide,
      });
    } else {
      result = await actions.createTicketType({
        name: typeName,
        description: typeDescription,
        fields: typeFields,
        howTo: howToGuide,
      });
    }
    setSaving(false);

    if (result.success) {
      toast.success(editingTypeId ? 'Ticket type updated' : 'Ticket type created');
      setIsDialogOpen(false);
    } else {
      toast.error(result.error.message);
    }
  };

  const handleAddField = () => {
    const newField: TicketField = {
      id: `f${Date.now()}`,
      name: '',
      type: 'text',
      required: false,
    };
    setTypeFields([...typeFields, newField]);
  };

  const handleUpdateField = (index: number, updates: Partial<TicketField>) => {
    const updated = [...typeFields];
    updated[index] = { ...updated[index], ...updates };
    setTypeFields(updated);
  };

  const handleRemoveField = (index: number) => {
    setTypeFields(typeFields.filter((_, i) => i !== index));
  };

  return (
    <div className="space-y-6">
      <div>
        <h1 className="text-3xl mb-2">Ticket Types</h1>
        <p className="text-muted-foreground">Configure ticket types, custom fields, and how-to documentation</p>
      </div>

      <div className="flex items-center justify-end">
        <Dialog open={isDialogOpen} onOpenChange={setIsDialogOpen}>
          <DialogTrigger asChild>
            <Button onClick={handleCreateNew}>
              <Plus className="size-4 mr-2" />
              New Ticket Type
            </Button>
          </DialogTrigger>
          <DialogContent className="max-w-3xl max-h-[90vh] overflow-y-auto">
            <DialogHeader>
              <DialogTitle>
                {editingTypeId ? 'Edit Ticket Type' : 'Create New Ticket Type'}
              </DialogTitle>
              <DialogDescription>
                Define the ticket type, custom fields, and how-to guide for DevOps team
              </DialogDescription>
            </DialogHeader>

            <div className="space-y-6 py-4">
              <div className="space-y-2">
                <Label htmlFor="type-name">Ticket Type Name *</Label>
                <Input
                  id="type-name"
                  placeholder="e.g., Deployment Request"
                  value={typeName}
                  onChange={(e) => setTypeName(e.target.value)}
                />
              </div>

              <div className="space-y-2">
                <Label htmlFor="type-desc">Description *</Label>
                <Textarea
                  id="type-desc"
                  placeholder="Describe when this ticket type should be used..."
                  value={typeDescription}
                  onChange={(e) => setTypeDescription(e.target.value)}
                  rows={2}
                />
                <p className="text-sm text-muted-foreground">
                  This description is used for AI auto-categorization
                </p>
              </div>

              <div className="space-y-3">
                <div className="flex items-center justify-between">
                  <Label>Custom Fields</Label>
                  <Button size="sm" variant="outline" onClick={handleAddField}>
                    <Plus className="size-4 mr-2" />
                    Add Field
                  </Button>
                </div>

                {typeFields.map((field, index) => (
                  <Card key={field.id}>
                    <CardContent className="pt-4">
                      <div className="grid grid-cols-2 gap-3">
                        <div className="space-y-2">
                          <Label>Field Name</Label>
                          <Input
                            placeholder="e.g., Environment"
                            value={field.name}
                            onChange={(e) => handleUpdateField(index, { name: e.target.value })}
                          />
                        </div>
                        <div className="space-y-2">
                          <Label>Field Type</Label>
                          <Select
                            value={field.type}
                            onValueChange={(v: any) => handleUpdateField(index, { type: v })}
                          >
                            <SelectTrigger>
                              <SelectValue />
                            </SelectTrigger>
                            <SelectContent>
                              <SelectItem value="text">Text</SelectItem>
                              <SelectItem value="textarea">Text Area</SelectItem>
                              <SelectItem value="select">Dropdown</SelectItem>
                              <SelectItem value="number">Number</SelectItem>
                              <SelectItem value="date">Date</SelectItem>
                            </SelectContent>
                          </Select>
                        </div>

                        {field.type === 'select' && (
                          <div className="col-span-2 space-y-2">
                            <Label>Options (comma-separated)</Label>
                            <Input
                              placeholder="Option 1, Option 2, Option 3"
                              value={field.options?.join(', ') || ''}
                              onChange={(e) => handleUpdateField(index, {
                                options: e.target.value.split(',').map(o => o.trim())
                              })}
                            />
                          </div>
                        )}

                        <div className="col-span-2 flex items-center justify-between">
                          <div className="flex items-center gap-2">
                            <input
                              type="checkbox"
                              id={`required-${field.id}`}
                              checked={field.required}
                              onChange={(e) => handleUpdateField(index, { required: e.target.checked })}
                              className="rounded"
                            />
                            <Label htmlFor={`required-${field.id}`} className="cursor-pointer">
                              Required field
                            </Label>
                          </div>
                          <Button
                            size="sm"
                            variant="ghost"
                            onClick={() => handleRemoveField(index)}
                          >
                            <Trash2 className="size-4 text-destructive" />
                          </Button>
                        </div>
                      </div>
                    </CardContent>
                  </Card>
                ))}
              </div>

              <div className="space-y-2">
                <Label htmlFor="how-to">How-To Guide for DevOps Team</Label>
                <Textarea
                  id="how-to"
                  placeholder="Provide step-by-step instructions for DevOps team members..."
                  value={howToGuide}
                  onChange={(e) => setHowToGuide(e.target.value)}
                  rows={8}
                />
                <p className="text-sm text-muted-foreground">
                  This guide will be shown to DevOps team members when they work on this ticket type
                </p>
              </div>

              <div className="flex justify-end gap-2 pt-4">
                <Button variant="outline" onClick={() => setIsDialogOpen(false)}>
                  Cancel
                </Button>
                <Button onClick={handleSave} disabled={saving}>
                  {saving && <Loader2 className="size-4 mr-2 animate-spin" />}
                  {editingTypeId ? 'Update' : 'Create'} Ticket Type
                </Button>
              </div>
            </div>
          </DialogContent>
        </Dialog>
      </div>

      <div className="space-y-4">
        {ticketTypes.map(type => (
          <Card key={type.id}>
            <CardHeader>
              <div className="flex items-start justify-between">
                <div className="flex-1">
                  <div className="flex items-center gap-2 mb-2">
                    <CardTitle>{type.name}</CardTitle>
                    <Badge variant="outline">
                      {type.fields.length} fields
                    </Badge>
                  </div>
                  <CardDescription>{type.description}</CardDescription>
                </div>
                <div className="flex gap-2">
                  <Button
                    size="sm"
                    variant="outline"
                    onClick={() => handleEdit(type)}
                  >
                    <Edit2 className="size-4" />
                  </Button>
                  <Button
                    size="sm"
                    variant="outline"
                    onClick={() => handleDelete(type.id)}
                    disabled={deletingIds.has(type.id)}
                  >
                    {deletingIds.has(type.id) ? (
                      <Loader2 className="size-4 animate-spin" />
                    ) : (
                      <Trash2 className="size-4 text-destructive" />
                    )}
                  </Button>
                </div>
              </div>
            </CardHeader>
            <CardContent>
              <div className="space-y-3">
                <div>
                  <p className="text-sm mb-2">Fields:</p>
                  <div className="flex flex-wrap gap-2">
                    {type.fields.map(field => (
                      <Badge key={field.id} variant="secondary">
                        {field.name} ({field.type})
                        {field.required && ' *'}
                      </Badge>
                    ))}
                  </div>
                </div>
                {type.howTo && (
                  <div>
                    <p className="text-sm flex items-center gap-2 mb-1">
                      <FileText className="size-4" />
                      Has How-To Guide
                    </p>
                  </div>
                )}
              </div>
            </CardContent>
          </Card>
        ))}
      </div>
    </div>
  );
}
