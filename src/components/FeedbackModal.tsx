import { useState } from 'react';
import { useAppStore } from '../hooks/useAppStore';
import { Button } from './ui/button';
import { Textarea } from './ui/textarea';
import { Label } from './ui/label';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from './ui/card';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from './ui/select';
import { Star, X, Loader2 } from 'lucide-react';
import { toast } from 'sonner@2.0.3';

interface FeedbackModalProps {
  ticketId: string;
  ticketNumber: string;
  ticketTitle: string;
  userRole: 'delivery' | 'devops';
  onClose: () => void;
}

export function FeedbackModal({ ticketId, ticketNumber, ticketTitle, userRole, onClose }: FeedbackModalProps) {
  const { actions } = useAppStore();
  const [rating, setRating] = useState<number>(0);
  const [category, setCategory] = useState<'process' | 'communication' | 'speed' | 'quality' | 'other'>('quality');
  const [suggestion, setSuggestion] = useState('');
  const [hoveredStar, setHoveredStar] = useState(0);
  const [saving, setSaving] = useState(false);

  const handleSubmit = async () => {
    if (rating === 0) {
      toast.error('Please select a rating');
      return;
    }

    setSaving(true);
    const result = await actions.submitFeedback({
      ticketId,
      ticketNumber,
      ticketTitle,
      rating: rating as 1 | 2 | 3 | 4 | 5,
      category,
      suggestion: suggestion.trim(),
      submittedBy: userRole,
    });
    setSaving(false);

    if (result.success) {
      toast.success('Feedback submitted. Thank you!');
      onClose();
    } else {
      toast.error(result.error.message);
    }
  };

  return (
    <div className="fixed inset-0 bg-black/50 z-50 flex items-center justify-center p-4">
      <Card className="w-full max-w-lg">
        <CardHeader>
          <div className="flex items-center justify-between">
            <div>
              <CardTitle>Submit Feedback</CardTitle>
              <CardDescription>
                For ticket {ticketNumber}: {ticketTitle}
              </CardDescription>
            </div>
            <Button variant="ghost" size="sm" onClick={onClose}>
              <X className="size-4" />
            </Button>
          </div>
        </CardHeader>
        <CardContent className="space-y-4">
          {/* Star Rating */}
          <div className="space-y-2">
            <Label>Rating *</Label>
            <div className="flex gap-1">
              {[1, 2, 3, 4, 5].map(star => (
                <button
                  key={star}
                  type="button"
                  onMouseEnter={() => setHoveredStar(star)}
                  onMouseLeave={() => setHoveredStar(0)}
                  onClick={() => setRating(star)}
                  className="p-1 transition-colors"
                >
                  <Star
                    className={`size-8 ${
                      star <= (hoveredStar || rating)
                        ? 'fill-yellow-400 text-yellow-400'
                        : 'text-gray-300'
                    }`}
                  />
                </button>
              ))}
            </div>
          </div>

          {/* Category */}
          <div className="space-y-2">
            <Label>Category</Label>
            <Select value={category} onValueChange={(v: any) => setCategory(v)}>
              <SelectTrigger><SelectValue /></SelectTrigger>
              <SelectContent>
                <SelectItem value="quality">Quality</SelectItem>
                <SelectItem value="speed">Speed</SelectItem>
                <SelectItem value="communication">Communication</SelectItem>
                <SelectItem value="process">Process</SelectItem>
                <SelectItem value="other">Other</SelectItem>
              </SelectContent>
            </Select>
          </div>

          {/* Suggestion */}
          <div className="space-y-2">
            <Label>Comments / Suggestions</Label>
            <Textarea
              value={suggestion}
              onChange={(e) => setSuggestion(e.target.value)}
              placeholder="Share your thoughts on how we can improve..."
              rows={4}
            />
          </div>

          <div className="flex justify-end gap-2">
            <Button variant="outline" onClick={onClose}>Cancel</Button>
            <Button onClick={handleSubmit} disabled={saving || rating === 0}>
              {saving && <Loader2 className="size-4 mr-2 animate-spin" />}
              Submit Feedback
            </Button>
          </div>
        </CardContent>
      </Card>
    </div>
  );
}
