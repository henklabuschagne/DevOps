import { useState, useEffect } from 'react';
import { Card, CardContent } from '../ui/card';
import { Button } from '../ui/button';
import { X, ChevronLeft, ChevronRight, Sparkles } from 'lucide-react';
import { Badge } from '../ui/badge';

export interface TourStep {
  target: string; // CSS selector
  title: string;
  content: string;
  placement?: 'top' | 'bottom' | 'left' | 'right';
  highlightPadding?: number;
}

interface OnboardingTourProps {
  steps: TourStep[];
  isOpen: boolean;
  onComplete: () => void;
  onSkip: () => void;
}

export function OnboardingTour({ steps, isOpen, onComplete, onSkip }: OnboardingTourProps) {
  const [currentStep, setCurrentStep] = useState(0);
  const [targetElement, setTargetElement] = useState<HTMLElement | null>(null);
  const [tooltipPosition, setTooltipPosition] = useState({ top: 0, left: 0 });

  const step = steps[currentStep];
  const isLastStep = currentStep === steps.length - 1;

  useEffect(() => {
    if (!isOpen || !step) return;

    const element = document.querySelector(step.target) as HTMLElement;
    if (element) {
      setTargetElement(element);
      
      // Scroll element into view
      element.scrollIntoView({ behavior: 'smooth', block: 'center' });
      
      // Calculate tooltip position
      const rect = element.getBoundingClientRect();
      const padding = step.highlightPadding || 8;
      
      let top = rect.top;
      let left = rect.left;

      switch (step.placement || 'bottom') {
        case 'top':
          top = rect.top - padding;
          left = rect.left + rect.width / 2;
          break;
        case 'bottom':
          top = rect.bottom + padding;
          left = rect.left + rect.width / 2;
          break;
        case 'left':
          top = rect.top + rect.height / 2;
          left = rect.left - padding;
          break;
        case 'right':
          top = rect.top + rect.height / 2;
          left = rect.right + padding;
          break;
      }

      setTooltipPosition({ top, left });
    }
  }, [currentStep, step, isOpen]);

  useEffect(() => {
    if (!isOpen) return;

    const handleEscape = (e: KeyboardEvent) => {
      if (e.key === 'Escape') {
        onSkip();
      }
    };

    window.addEventListener('keydown', handleEscape);
    return () => window.removeEventListener('keydown', handleEscape);
  }, [isOpen, onSkip]);

  if (!isOpen || !step) return null;

  const handleNext = () => {
    if (isLastStep) {
      onComplete();
    } else {
      setCurrentStep(currentStep + 1);
    }
  };

  const handlePrevious = () => {
    if (currentStep > 0) {
      setCurrentStep(currentStep - 1);
    }
  };

  return (
    <>
      {/* Backdrop overlay */}
      <div className="fixed inset-0 bg-black/50 z-[100]" onClick={onSkip} />

      {/* Highlight spotlight */}
      {targetElement && (
        <div
          className="fixed z-[101] pointer-events-none"
          style={{
            top: targetElement.getBoundingClientRect().top - (step.highlightPadding || 8),
            left: targetElement.getBoundingClientRect().left - (step.highlightPadding || 8),
            width: targetElement.getBoundingClientRect().width + (step.highlightPadding || 8) * 2,
            height: targetElement.getBoundingClientRect().height + (step.highlightPadding || 8) * 2,
            boxShadow: '0 0 0 9999px rgba(0, 0, 0, 0.5)',
            borderRadius: '8px',
            transition: 'all 0.3s ease',
          }}
        />
      )}

      {/* Tooltip */}
      <Card
        className="fixed z-[102] w-96 shadow-2xl"
        style={{
          top: tooltipPosition.top,
          left: tooltipPosition.left,
          transform: getTooltipTransform(step.placement || 'bottom'),
        }}
      >
        <CardContent className="p-6">
          <div className="flex items-start justify-between mb-4">
            <div className="flex items-center gap-2">
              <Sparkles className="h-5 w-5 text-primary" />
              <Badge variant="secondary">
                {currentStep + 1} of {steps.length}
              </Badge>
            </div>
            <Button
              variant="ghost"
              size="icon"
              onClick={onSkip}
              className="h-8 w-8"
              aria-label="Close tour"
            >
              <X className="h-4 w-4" />
            </Button>
          </div>

          <h3 className="text-lg font-semibold mb-2">{step.title}</h3>
          <p className="text-sm text-muted-foreground mb-6">{step.content}</p>

          <div className="flex items-center justify-between">
            <Button
              variant="ghost"
              size="sm"
              onClick={onSkip}
            >
              Skip Tour
            </Button>

            <div className="flex gap-2">
              {currentStep > 0 && (
                <Button
                  variant="outline"
                  size="sm"
                  onClick={handlePrevious}
                >
                  <ChevronLeft className="h-4 w-4 mr-1" />
                  Previous
                </Button>
              )}
              <Button
                size="sm"
                onClick={handleNext}
              >
                {isLastStep ? 'Finish' : 'Next'}
                {!isLastStep && <ChevronRight className="h-4 w-4 ml-1" />}
              </Button>
            </div>
          </div>

          {/* Progress dots */}
          <div className="flex justify-center gap-1.5 mt-4">
            {steps.map((_, index) => (
              <div
                key={index}
                className={`h-1.5 rounded-full transition-all ${
                  index === currentStep
                    ? 'w-6 bg-primary'
                    : 'w-1.5 bg-muted'
                }`}
              />
            ))}
          </div>
        </CardContent>
      </Card>
    </>
  );
}

function getTooltipTransform(placement: 'top' | 'bottom' | 'left' | 'right'): string {
  switch (placement) {
    case 'top':
      return 'translate(-50%, -100%)';
    case 'bottom':
      return 'translate(-50%, 16px)';
    case 'left':
      return 'translate(-100%, -50%)';
    case 'right':
      return 'translate(16px, -50%)';
    default:
      return 'translate(-50%, 16px)';
  }
}

// Hook to manage tour state
export function useOnboardingTour(tourKey: string) {
  const [isOpen, setIsOpen] = useState(false);

  useEffect(() => {
    const hasCompletedTour = localStorage.getItem(`tour_${tourKey}_completed`);
    if (!hasCompletedTour) {
      // Show tour after a short delay
      const timer = setTimeout(() => {
        setIsOpen(true);
      }, 1000);
      return () => clearTimeout(timer);
    }
  }, [tourKey]);

  const handleComplete = () => {
    localStorage.setItem(`tour_${tourKey}_completed`, 'true');
    setIsOpen(false);
  };

  const handleSkip = () => {
    localStorage.setItem(`tour_${tourKey}_completed`, 'true');
    setIsOpen(false);
  };

  const restartTour = () => {
    localStorage.removeItem(`tour_${tourKey}_completed`);
    setIsOpen(true);
  };

  return {
    isOpen,
    handleComplete,
    handleSkip,
    restartTour,
  };
}
