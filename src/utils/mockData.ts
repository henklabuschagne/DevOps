export interface TicketField {
  id: string;
  name: string;
  type: 'text' | 'textarea' | 'select' | 'number' | 'date';
  required: boolean;
  options?: string[];
}

export interface TicketType {
  id: string;
  name: string;
  description: string;
  fields: TicketField[];
  howTo: string;
}

export interface Ticket {
  id: string;
  ticketNumber: string;
  type: string;
  title: string;
  description: string;
  status: 'open' | 'in-progress' | 'resolved' | 'closed';
  priority: 'low' | 'medium' | 'high' | 'critical';
  createdBy: string;
  assignedTo: string;
  createdAt: string;
  updatedAt: string;
  fieldData: Record<string, any>;
  timeSpentDelivery: number; // minutes
  timeSpentDevOps: number; // minutes
  comments: Comment[];
  zohoTicketId?: string;
  kbStatus?: 'pending' | 'completed' | 'not-needed'; // KB processing status
  kbProcessedBy?: string; // Admin user ID who processed it
  kbProcessedAt?: string; // Timestamp when processed
}

export interface Comment {
  id: string;
  author: string;
  role: string;
  text: string;
  timestamp: string;
  timeSpent?: number;
}

export interface User {
  id: string;
  name: string;
  email: string;
  role: 'admin' | 'delivery' | 'devops';
}

export interface Client {
  id: string;
  name: string;
  contactPerson: string;
  email: string;
  phone: string;
  status: 'active' | 'inactive';
  createdAt: string;
}

export interface Team {
  id: string;
  name: string;
  members: string[]; // User IDs
  lead: string; // User ID
  availability: string;
}

export interface KnowledgeBaseItem {
  id: string;
  title: string;
  solution: string;
  ticketType: string;
  similarity: number;
}

// Mock Users - Expanded with more team members
export const mockUsers: User[] = [
  // Admins
  { id: '1', name: 'Admin User', email: 'admin@company.com', role: 'admin' },
  { id: '101', name: 'Jennifer Martinez', email: 'jennifer.martinez@company.com', role: 'admin' },
  { id: '102', name: 'Robert Taylor', email: 'robert.taylor@company.com', role: 'admin' },
  
  // Delivery Team
  { id: '2', name: 'Sarah Johnson', email: 'sarah@company.com', role: 'delivery' },
  { id: '3', name: 'Mike Chen', email: 'mike@company.com', role: 'delivery' },
  { id: '201', name: 'Emily Davis', email: 'emily.davis@company.com', role: 'delivery' },
  { id: '202', name: 'David Wilson', email: 'david.wilson@company.com', role: 'delivery' },
  { id: '203', name: 'Lisa Anderson', email: 'lisa.anderson@company.com', role: 'delivery' },
  { id: '204', name: 'Kevin Brown', email: 'kevin.brown@company.com', role: 'delivery' },
  { id: '205', name: 'Rachel Green', email: 'rachel.green@company.com', role: 'delivery' },
  { id: '206', name: 'Tom Harris', email: 'tom.harris@company.com', role: 'delivery' },
  
  // DevOps Team
  { id: '4', name: 'Alex Rodriguez', email: 'alex@company.com', role: 'devops' },
  { id: '5', name: 'Emma Williams', email: 'emma@company.com', role: 'devops' },
  { id: '6', name: 'James Smith', email: 'james@company.com', role: 'devops' },
  { id: '301', name: 'Chris Thompson', email: 'chris.thompson@company.com', role: 'devops' },
  { id: '302', name: 'Amanda Lee', email: 'amanda.lee@company.com', role: 'devops' },
  { id: '303', name: 'Daniel Park', email: 'daniel.park@company.com', role: 'devops' },
  { id: '304', name: 'Sophia Garcia', email: 'sophia.garcia@company.com', role: 'devops' },
  { id: '305', name: 'Ryan Mitchell', email: 'ryan.mitchell@company.com', role: 'devops' },
];

// Mock Clients
export const mockClients: Client[] = [
  {
    id: 'c1',
    name: 'Acme Corporation',
    contactPerson: 'John Doe',
    email: 'john.doe@acme.com',
    phone: '+1-555-0100',
    status: 'active',
    createdAt: '2025-01-15T10:00:00Z',
  },
  {
    id: 'c2',
    name: 'TechStart Industries',
    contactPerson: 'Jane Smith',
    email: 'jane.smith@techstart.com',
    phone: '+1-555-0200',
    status: 'active',
    createdAt: '2025-02-10T14:30:00Z',
  },
  {
    id: 'c3',
    name: 'Global Solutions Inc',
    contactPerson: 'Michael Brown',
    email: 'michael.brown@globalsolutions.com',
    phone: '+1-555-0300',
    status: 'active',
    createdAt: '2025-03-05T09:00:00Z',
  },
  {
    id: 'c4',
    name: 'Innovate Labs',
    contactPerson: 'Sarah Wilson',
    email: 'sarah.wilson@innovatelabs.com',
    phone: '+1-555-0400',
    status: 'active',
    createdAt: '2025-04-20T11:00:00Z',
  },
  {
    id: 'c5',
    name: 'Digital Dynamics',
    contactPerson: 'David Martinez',
    email: 'david.martinez@digitaldynamics.com',
    phone: '+1-555-0500',
    status: 'active',
    createdAt: '2025-05-12T13:00:00Z',
  },
  {
    id: 'c6',
    name: 'CloudFirst Systems',
    contactPerson: 'Emily Chen',
    email: 'emily.chen@cloudfirst.com',
    phone: '+1-555-0600',
    status: 'active',
    createdAt: '2025-06-08T10:30:00Z',
  },
  {
    id: 'c7',
    name: 'DataFlow Analytics',
    contactPerson: 'Robert Johnson',
    email: 'robert.johnson@dataflow.com',
    phone: '+1-555-0700',
    status: 'inactive',
    createdAt: '2024-12-01T08:00:00Z',
  },
];

// Mock Teams
export const mockTeams: Team[] = [
  {
    id: 't1',
    name: 'Platform Team',
    members: ['4', '5', '301', '302'],
    lead: '4',
    availability: 'Available',
  },
  {
    id: 't2',
    name: 'Infrastructure Team',
    members: ['6', '303', '304'],
    lead: '6',
    availability: 'Available',
  },
  {
    id: 't3',
    name: 'Security Team',
    members: ['305'],
    lead: '305',
    availability: 'Busy',
  },
  {
    id: 't4',
    name: 'Frontend Delivery',
    members: ['2', '201', '203', '205'],
    lead: '2',
    availability: 'Available',
  },
  {
    id: 't5',
    name: 'Backend Delivery',
    members: ['3', '202', '204', '206'],
    lead: '3',
    availability: 'Available',
  },
];

// Mock Ticket Types - Expanded with more types
export const mockTicketTypes: TicketType[] = [
  {
    id: '1',
    name: 'Deployment Request',
    description: 'Request for deploying application to production or staging environment',
    fields: [
      { id: 'f1', name: 'Application Name', type: 'text', required: true },
      { id: 'f2', name: 'Environment', type: 'select', required: true, options: ['Development', 'Staging', 'Production'] },
      { id: 'f3', name: 'Version/Branch', type: 'text', required: true },
      { id: 'f4', name: 'Deployment Date', type: 'date', required: true },
      { id: 'f5', name: 'Rollback Plan', type: 'textarea', required: true },
    ],
    howTo: `# Deployment Request Guide

## Steps to Action:
1. Verify the application name and environment
2. Check the version/branch exists in the repository
3. Review the rollback plan for completeness
4. Validate deployment date with the team calendar
5. Execute deployment using the CI/CD pipeline
6. Monitor application health post-deployment
7. Update ticket with deployment logs

## Common Issues:
- **Branch not found**: Verify with delivery team the correct branch name
- **Environment access**: Ensure you have proper credentials
- **Failed deployment**: Check logs and execute rollback plan immediately

## Checklist:
- [ ] Version verified in repository
- [ ] Environment credentials confirmed
- [ ] Rollback plan reviewed
- [ ] Deployment executed
- [ ] Health check passed
- [ ] Ticket updated with results`
  },
  {
    id: '2',
    name: 'Access Request',
    description: 'Request for access to systems, databases, or infrastructure resources',
    fields: [
      { id: 'f6', name: 'Resource Name', type: 'text', required: true },
      { id: 'f7', name: 'Access Type', type: 'select', required: true, options: ['Read Only', 'Read/Write', 'Admin'] },
      { id: 'f8', name: 'Justification', type: 'textarea', required: true },
      { id: 'f9', name: 'Duration', type: 'select', required: true, options: ['Temporary (1 week)', 'Temporary (1 month)', 'Permanent'] },
      { id: 'f10', name: 'Manager Approval', type: 'text', required: true },
    ],
    howTo: `# Access Request Guide

## Steps to Action:
1. Verify manager approval is valid
2. Check if user already has existing access
3. Determine appropriate access level based on justification
4. Create user account or modify existing permissions
5. Document access granted in access control system
6. Notify user of access details
7. Set reminder for temporary access expiration

## Security Considerations:
- Always verify manager approval before granting access
- Apply principle of least privilege
- Document all access changes
- For production access, require additional approval

## Access Tools:
- AWS IAM for cloud resources
- Active Directory for internal systems
- Database user management tools`
  },
  {
    id: '3',
    name: 'Infrastructure Issue',
    description: 'Report problems with servers, networks, or infrastructure performance',
    fields: [
      { id: 'f11', name: 'Affected System', type: 'text', required: true },
      { id: 'f12', name: 'Issue Type', type: 'select', required: true, options: ['Server Down', 'Slow Performance', 'Network Issue', 'Storage Full', 'Other'] },
      { id: 'f13', name: 'Impact', type: 'select', required: true, options: ['No Impact', 'Minor Impact', 'Major Impact', 'Critical Outage'] },
      { id: 'f14', name: 'Error Messages', type: 'textarea', required: false },
      { id: 'f15', name: 'When Started', type: 'date', required: true },
    ],
    howTo: `# Infrastructure Issue Guide

## Immediate Actions:
1. Assess the severity and impact
2. Check monitoring dashboards (DataDog, CloudWatch, etc.)
3. Review recent changes in change log
4. If critical, page on-call engineer

## Investigation Steps:
1. Check system logs for errors
2. Verify network connectivity
3. Check resource utilization (CPU, memory, disk)
4. Review recent deployments or changes
5. Check dependencies and external services

## Resolution:
1. Apply appropriate fix based on issue type
2. Monitor system to ensure stability
3. Document root cause analysis
4. Update runbooks if new issue pattern
5. Implement preventive measures

## Common Solutions:
- **Server Down**: Check status, restart service, verify health checks
- **Slow Performance**: Check resource usage, scale if needed
- **Storage Full**: Clean up logs, expand storage
- **Network Issue**: Check firewall rules, DNS, routing`
  },
  {
    id: '4',
    name: 'CI/CD Pipeline Issue',
    description: 'Problems with build, test, or deployment pipelines',
    fields: [
      { id: 'f16', name: 'Pipeline Name', type: 'text', required: true },
      { id: 'f17', name: 'Build Number', type: 'text', required: false },
      { id: 'f18', name: 'Stage Failed', type: 'select', required: true, options: ['Build', 'Test', 'Deploy', 'Other'] },
      { id: 'f19', name: 'Error Output', type: 'textarea', required: true },
    ],
    howTo: `# CI/CD Pipeline Issue Guide

## Diagnosis:
1. Review the pipeline logs for the specific build
2. Identify which stage failed
3. Check for recent pipeline configuration changes
4. Verify credentials and access tokens

## Common Issues:
- **Build failures**: Check dependencies, environment variables
- **Test failures**: Review test logs, may be application issue
- **Deploy failures**: Check deployment credentials, target environment

## Resolution Steps:
1. Fix the root cause (code, config, or credentials)
2. Re-run the pipeline
3. If urgent, consider manual deployment with proper approval
4. Update pipeline documentation if new issue pattern`
  },
  {
    id: '5',
    name: 'Security Concern',
    description: 'Report security vulnerabilities or suspicious activity',
    fields: [
      { id: 'f20', name: 'Concern Type', type: 'select', required: true, options: ['Vulnerability', 'Suspicious Activity', 'Compliance Issue', 'Other'] },
      { id: 'f21', name: 'Affected System', type: 'text', required: true },
      { id: 'f22', name: 'Details', type: 'textarea', required: true },
      { id: 'f23', name: 'Severity Assessment', type: 'select', required: true, options: ['Low', 'Medium', 'High', 'Critical'] },
    ],
    howTo: `# Security Concern Guide

## CRITICAL: High and Critical severity issues require immediate action

## Steps to Action:
1. Assess the severity immediately
2. For Critical issues: Engage security team and management
3. Document all findings
4. Isolate affected systems if necessary
5. Apply security patches or mitigations
6. Conduct post-incident review

## Security Response:
- Follow incident response playbook
- Preserve evidence and logs
- Notify stakeholders based on severity
- Document timeline and actions taken

## Prevention:
- Update security documentation
- Schedule security training if needed
- Implement monitoring for similar issues`
  },
  {
    id: '6',
    name: 'Database Maintenance',
    description: 'Request for database maintenance, optimization, or schema changes',
    fields: [
      { id: 'f24', name: 'Database Name', type: 'text', required: true },
      { id: 'f25', name: 'Maintenance Type', type: 'select', required: true, options: ['Schema Change', 'Index Optimization', 'Backup/Restore', 'Performance Tuning', 'Other'] },
      { id: 'f26', name: 'SQL Scripts', type: 'textarea', required: false },
      { id: 'f27', name: 'Backup Required', type: 'select', required: true, options: ['Yes', 'No'] },
      { id: 'f28', name: 'Estimated Downtime', type: 'text', required: false },
    ],
    howTo: `# Database Maintenance Guide

## Pre-Maintenance:
1. Review and validate all SQL scripts
2. Create full database backup
3. Schedule maintenance window with stakeholders
4. Prepare rollback scripts
5. Test scripts in non-production environment

## During Maintenance:
1. Enable maintenance mode if applicable
2. Execute backup
3. Run maintenance scripts
4. Verify data integrity
5. Run performance tests

## Post-Maintenance:
1. Disable maintenance mode
2. Monitor application performance
3. Check error logs
4. Update documentation
5. Notify stakeholders of completion`
  },
  {
    id: '7',
    name: 'SSL Certificate Renewal',
    description: 'Request for SSL/TLS certificate installation or renewal',
    fields: [
      { id: 'f29', name: 'Domain Name', type: 'text', required: true },
      { id: 'f30', name: 'Certificate Type', type: 'select', required: true, options: ['Wildcard', 'Single Domain', 'Multi-Domain'] },
      { id: 'f31', name: 'Expiration Date', type: 'date', required: true },
      { id: 'f32', name: 'Certificate Provider', type: 'text', required: false },
    ],
    howTo: `# SSL Certificate Renewal Guide

## Steps to Action:
1. Generate Certificate Signing Request (CSR)
2. Submit CSR to certificate authority
3. Validate domain ownership
4. Download certificate files
5. Install certificate on server/load balancer
6. Update certificate chain
7. Verify SSL configuration
8. Test HTTPS access
9. Update certificate expiration monitoring

## Important:
- Renew certificates at least 30 days before expiration
- Keep private keys secure
- Update all relevant load balancers and servers
- Test across different browsers`
  },
  {
    id: '8',
    name: 'Monitoring & Alerting',
    description: 'Request for setting up monitoring, alerts, or dashboards',
    fields: [
      { id: 'f33', name: 'Resource to Monitor', type: 'text', required: true },
      { id: 'f34', name: 'Metric Type', type: 'select', required: true, options: ['Performance', 'Availability', 'Error Rate', 'Custom Metric'] },
      { id: 'f35', name: 'Alert Threshold', type: 'text', required: true },
      { id: 'f36', name: 'Notification Channel', type: 'select', required: true, options: ['Email', 'Slack', 'PagerDuty', 'SMS'] },
    ],
    howTo: `# Monitoring & Alerting Guide

## Setup Steps:
1. Identify metrics to monitor
2. Configure data collection
3. Set appropriate thresholds
4. Create alert rules
5. Configure notification channels
6. Test alert delivery
7. Create dashboard if needed
8. Document monitoring setup

## Best Practices:
- Set realistic thresholds to avoid alert fatigue
- Use multiple notification channels for critical alerts
- Review and adjust thresholds regularly
- Include runbook links in alerts`
  },
  {
    id: '9',
    name: 'Backup & Recovery',
    description: 'Request for data backup, restore, or disaster recovery operations',
    fields: [
      { id: 'f37', name: 'System/Database', type: 'text', required: true },
      { id: 'f38', name: 'Operation Type', type: 'select', required: true, options: ['Backup', 'Restore', 'DR Test', 'Backup Schedule Change'] },
      { id: 'f39', name: 'Restore Point Date', type: 'date', required: false },
      { id: 'f40', name: 'Recovery Time Objective', type: 'text', required: false },
    ],
    howTo: `# Backup & Recovery Guide

## For Backup Requests:
1. Verify backup schedule and retention policy
2. Ensure sufficient storage space
3. Execute backup process
4. Verify backup integrity
5. Document backup location and size

## For Restore Requests:
1. Verify restore point availability
2. Create current backup before restore
3. Prepare target environment
4. Execute restore process
5. Verify data integrity
6. Perform application testing
7. Update stakeholders

## Critical Notes:
- Always test backups regularly
- Document restore procedures
- Maintain backup retention policy`
  },
  {
    id: '10',
    name: 'Network Configuration',
    description: 'Request for firewall rules, DNS changes, or network configuration',
    fields: [
      { id: 'f41', name: 'Configuration Type', type: 'select', required: true, options: ['Firewall Rule', 'DNS Change', 'Load Balancer', 'VPN Setup', 'Other'] },
      { id: 'f42', name: 'Source/Destination', type: 'text', required: true },
      { id: 'f43', name: 'Port/Protocol', type: 'text', required: false },
      { id: 'f44', name: 'Business Justification', type: 'textarea', required: true },
    ],
    howTo: `# Network Configuration Guide

## Pre-Implementation:
1. Review security implications
2. Verify no conflicts with existing rules
3. Get security team approval if needed
4. Schedule change window

## Implementation:
1. Document current configuration
2. Apply changes in test environment first
3. Apply changes to production
4. Verify connectivity
5. Test affected applications

## Post-Implementation:
1. Document changes in network diagram
2. Update firewall documentation
3. Monitor for issues
4. Update change log`
  },
];

// Mock Tickets - Greatly expanded with comprehensive historical data
export const mockTickets: Ticket[] = [
  // Recent tickets (November 2025)
  {
    id: '1',
    ticketNumber: 'DVOPS-1001',
    type: '1',
    title: 'Deploy Customer Portal v2.1.0 to Production',
    description: 'Need to deploy the new customer portal version to production environment for the scheduled release.',
    status: 'in-progress',
    priority: 'high',
    createdBy: '2',
    assignedTo: '4',
    createdAt: '2025-11-23T09:30:00Z',
    updatedAt: '2025-11-23T14:20:00Z',
    fieldData: {
      f1: 'Customer Portal',
      f2: 'Production',
      f3: 'release/v2.1.0',
      f4: '2025-11-24',
      f5: 'Rollback to v2.0.9 using blue-green deployment switch. Database migrations are backward compatible.',
    },
    timeSpentDelivery: 45,
    timeSpentDevOps: 120,
    comments: [
      {
        id: 'c1',
        author: 'Sarah Johnson',
        role: 'delivery',
        text: 'Urgent deployment needed for customer-facing features. All tests passing in staging.',
        timestamp: '2025-11-23T09:30:00Z',
      },
      {
        id: 'c2',
        author: 'Alex Rodriguez',
        role: 'devops',
        text: 'Started deployment process. Verified rollback plan. ETA 30 minutes.',
        timestamp: '2025-11-23T14:20:00Z',
        timeSpent: 60,
      },
    ],
    zohoTicketId: 'ZD-8821',
    kbStatus: 'pending',
  },
  {
    id: '2',
    ticketNumber: 'DVOPS-1002',
    type: '2',
    title: 'Database Read Access for Analytics Team',
    description: 'Analytics team needs read-only access to production database for reporting.',
    status: 'resolved',
    priority: 'medium',
    createdBy: '3',
    assignedTo: '5',
    createdAt: '2025-11-22T11:00:00Z',
    updatedAt: '2025-11-23T10:15:00Z',
    fieldData: {
      f6: 'Production MySQL Database',
      f7: 'Read Only',
      f8: 'Analytics team needs access to generate monthly business reports and customer insights.',
      f9: 'Permanent',
      f10: 'Jane Doe (jane.doe@company.com)',
    },
    timeSpentDelivery: 20,
    timeSpentDevOps: 90,
    comments: [
      {
        id: 'c3',
        author: 'Mike Chen',
        role: 'delivery',
        text: 'Manager approval attached. Need access by end of week for monthly reporting.',
        timestamp: '2025-11-22T11:00:00Z',
      },
      {
        id: 'c4',
        author: 'Emma Williams',
        role: 'devops',
        text: 'Manager approval verified. Created read-only replica user with SELECT permissions only. Credentials sent via secure channel.',
        timestamp: '2025-11-23T10:15:00Z',
        timeSpent: 90,
      },
    ],
    zohoTicketId: 'ZD-8819',
    kbStatus: 'completed',
    kbProcessedBy: '1',
    kbProcessedAt: '2025-11-23T15:00:00Z',
  },
  {
    id: '3',
    ticketNumber: 'DVOPS-1003',
    type: '3',
    title: 'API Server Slow Response Times',
    description: 'Our main API server is responding very slowly. Customers are experiencing timeouts.',
    status: 'open',
    priority: 'critical',
    createdBy: '2',
    assignedTo: '6',
    createdAt: '2025-11-24T08:15:00Z',
    updatedAt: '2025-11-24T08:15:00Z',
    fieldData: {
      f11: 'api.company.com (Load Balancer)',
      f12: 'Slow Performance',
      f13: 'Major Impact',
      f14: 'HTTP 504 Gateway Timeout errors. Average response time increased from 200ms to 5000ms.',
      f15: '2025-11-24',
    },
    timeSpentDelivery: 15,
    timeSpentDevOps: 0,
    comments: [
      {
        id: 'c5',
        author: 'Sarah Johnson',
        role: 'delivery',
        text: 'URGENT: Multiple customer complaints. Response times are 20x normal. Please investigate immediately.',
        timestamp: '2025-11-24T08:15:00Z',
      },
    ],
    zohoTicketId: 'ZD-8822',
    kbStatus: 'pending',
  },
  {
    id: '4',
    ticketNumber: 'DVOPS-1004',
    type: '4',
    title: 'Mobile App Build Pipeline Failing',
    description: 'The iOS build pipeline has been failing for the last 3 builds.',
    status: 'open',
    priority: 'high',
    createdBy: '3',
    assignedTo: '4',
    createdAt: '2025-11-24T07:00:00Z',
    updatedAt: '2025-11-24T07:00:00Z',
    fieldData: {
      f16: 'mobile-app-ios',
      f17: '#342',
      f18: 'Build',
      f19: 'Error: CocoaPods could not find compatible versions for pod "Firebase/Auth". Dependency resolution failed.',
    },
    timeSpentDelivery: 30,
    timeSpentDevOps: 0,
    comments: [],
    zohoTicketId: 'ZD-8823',
    kbStatus: 'pending',
  },
  {
    id: '5',
    ticketNumber: 'DVOPS-1005',
    type: '7',
    title: 'SSL Certificate Renewal for main domain',
    description: 'SSL certificate for company.com expires in 15 days. Need renewal and deployment.',
    status: 'open',
    priority: 'high',
    createdBy: '201',
    assignedTo: '301',
    createdAt: '2025-11-24T10:00:00Z',
    updatedAt: '2025-11-24T10:00:00Z',
    fieldData: {
      f29: 'company.com',
      f30: 'Wildcard',
      f31: '2025-12-09',
      f32: 'DigiCert',
    },
    timeSpentDelivery: 20,
    timeSpentDevOps: 0,
    comments: [
      {
        id: 'c100',
        author: 'Emily Davis',
        role: 'delivery',
        text: 'Certificate expires soon. Please prioritize renewal to avoid service disruption.',
        timestamp: '2025-11-24T10:00:00Z',
        timeSpent: 20,
      },
    ],
    kbStatus: 'pending',
  },
  {
    id: '6',
    ticketNumber: 'DVOPS-1006',
    type: '8',
    title: 'Setup Monitoring for New Microservice',
    description: 'Need to setup monitoring and alerting for the new payment processing microservice.',
    status: 'in-progress',
    priority: 'medium',
    createdBy: '202',
    assignedTo: '302',
    createdAt: '2025-11-23T14:00:00Z',
    updatedAt: '2025-11-24T09:00:00Z',
    fieldData: {
      f33: 'payment-processor-service',
      f34: 'Performance',
      f35: 'Response time > 500ms or error rate > 1%',
      f36: 'Slack',
    },
    timeSpentDelivery: 30,
    timeSpentDevOps: 60,
    comments: [
      {
        id: 'c110',
        author: 'David Wilson',
        role: 'delivery',
        text: 'New payment service launched. Need monitoring for performance and errors.',
        timestamp: '2025-11-23T14:00:00Z',
        timeSpent: 30,
      },
      {
        id: 'c111',
        author: 'Amanda Lee',
        role: 'devops',
        text: 'Setting up CloudWatch metrics and Slack alerts. Will create dashboard as well.',
        timestamp: '2025-11-24T09:00:00Z',
        timeSpent: 60,
      },
    ],
    kbStatus: 'pending',
  },
  {
    id: '7',
    ticketNumber: 'DVOPS-1007',
    type: '10',
    title: 'Firewall Rule for External API Integration',
    description: 'Need to whitelist external API endpoints for new integration with payment gateway.',
    status: 'resolved',
    priority: 'high',
    createdBy: '3',
    assignedTo: '303',
    createdAt: '2025-11-22T08:00:00Z',
    updatedAt: '2025-11-22T16:00:00Z',
    fieldData: {
      f41: 'Firewall Rule',
      f42: 'api.paymentgateway.com (52.123.45.67)',
      f43: 'HTTPS/443',
      f44: 'Required for payment processing integration. External vendor API.',
    },
    timeSpentDelivery: 25,
    timeSpentDevOps: 90,
    comments: [
      {
        id: 'c120',
        author: 'Mike Chen',
        role: 'delivery',
        text: 'Payment gateway integration blocked. Need firewall rule for API access.',
        timestamp: '2025-11-22T08:00:00Z',
        timeSpent: 25,
      },
      {
        id: 'c121',
        author: 'Daniel Park',
        role: 'devops',
        text: 'Firewall rule added. Tested connectivity. Integration should work now.',
        timestamp: '2025-11-22T16:00:00Z',
        timeSpent: 90,
      },
    ],
    zohoTicketId: 'ZD-8820',
    kbStatus: 'completed',
    kbProcessedBy: '1',
    kbProcessedAt: '2025-11-22T17:00:00Z',
  },
  {
    id: '8',
    ticketNumber: 'DVOPS-1000',
    type: '1',
    title: 'Deploy Payment Service v1.5.2',
    description: 'Deploy updated payment service with new fraud detection features.',
    status: 'resolved',
    priority: 'high',
    createdBy: '2',
    assignedTo: '5',
    createdAt: '2025-11-18T10:00:00Z',
    updatedAt: '2025-11-18T16:30:00Z',
    fieldData: {
      f1: 'Payment Service',
      f2: 'Production',
      f3: 'release/v1.5.2',
      f4: '2025-11-18',
      f5: 'Rollback using previous Docker image tag v1.5.1',
    },
    timeSpentDelivery: 30,
    timeSpentDevOps: 180,
    comments: [
      {
        id: 'c10',
        author: 'Sarah Johnson',
        role: 'delivery',
        text: 'Payment service deployment for new fraud detection.',
        timestamp: '2025-11-18T10:00:00Z',
        timeSpent: 30,
      },
      {
        id: 'c11',
        author: 'Emma Williams',
        role: 'devops',
        text: 'Deployment completed successfully. All health checks passed.',
        timestamp: '2025-11-18T16:30:00Z',
        timeSpent: 180,
      },
    ],
    zohoTicketId: 'ZD-8815',
    kbStatus: 'completed',
    kbProcessedBy: '1',
    kbProcessedAt: '2025-11-19T09:00:00Z',
  },
  {
    id: '9',
    ticketNumber: 'DVOPS-999',
    type: '3',
    title: 'Database Connection Pool Exhaustion',
    description: 'Production database experiencing connection pool exhaustion during peak hours.',
    status: 'closed',
    priority: 'critical',
    createdBy: '2',
    assignedTo: '6',
    createdAt: '2025-11-15T14:00:00Z',
    updatedAt: '2025-11-16T11:00:00Z',
    fieldData: {
      f11: 'prod-mysql-01',
      f12: 'Slow Performance',
      f13: 'Critical Outage',
      f14: 'Connection pool maxed at 100 connections. Applications timing out.',
      f15: '2025-11-15',
    },
    timeSpentDelivery: 45,
    timeSpentDevOps: 240,
    comments: [
      {
        id: 'c20',
        author: 'Sarah Johnson',
        role: 'delivery',
        text: 'Critical issue - customers cannot complete transactions.',
        timestamp: '2025-11-15T14:00:00Z',
        timeSpent: 45,
      },
      {
        id: 'c21',
        author: 'James Smith',
        role: 'devops',
        text: 'Increased connection pool size to 200 and added connection leak detection. Monitoring for stability.',
        timestamp: '2025-11-16T11:00:00Z',
        timeSpent: 240,
      },
    ],
    zohoTicketId: 'ZD-8810',
    kbStatus: 'completed',
    kbProcessedBy: '1',
    kbProcessedAt: '2025-11-17T10:00:00Z',
  },
  {
    id: '10',
    ticketNumber: 'DVOPS-998',
    type: '2',
    title: 'VPN Access for Remote Developer',
    description: 'New remote developer needs VPN access to development environment.',
    status: 'resolved',
    priority: 'low',
    createdBy: '3',
    assignedTo: '4',
    createdAt: '2025-11-10T09:00:00Z',
    updatedAt: '2025-11-10T14:00:00Z',
    fieldData: {
      f6: 'Development VPN',
      f7: 'Read/Write',
      f8: 'New team member joining development team.',
      f9: 'Permanent',
      f10: 'John Manager (john.manager@company.com)',
    },
    timeSpentDelivery: 15,
    timeSpentDevOps: 45,
    comments: [
      {
        id: 'c30',
        author: 'Mike Chen',
        role: 'delivery',
        text: 'New developer starting Monday, needs VPN setup.',
        timestamp: '2025-11-10T09:00:00Z',
        timeSpent: 15,
      },
      {
        id: 'c31',
        author: 'Alex Rodriguez',
        role: 'devops',
        text: 'VPN account created and credentials sent. Access verified.',
        timestamp: '2025-11-10T14:00:00Z',
        timeSpent: 45,
      },
    ],
    zohoTicketId: 'ZD-8805',
    kbStatus: 'not-needed',
    kbProcessedBy: '1',
    kbProcessedAt: '2025-11-11T09:00:00Z',
  },
  {
    id: '11',
    ticketNumber: 'DVOPS-997',
    type: '6',
    title: 'Database Schema Migration for User Profiles',
    description: 'Add new columns for enhanced user profile features.',
    status: 'resolved',
    priority: 'medium',
    createdBy: '203',
    assignedTo: '304',
    createdAt: '2025-11-08T10:00:00Z',
    updatedAt: '2025-11-09T14:00:00Z',
    fieldData: {
      f24: 'users_db',
      f25: 'Schema Change',
      f26: 'ALTER TABLE users ADD COLUMN avatar_url VARCHAR(255);\nALTER TABLE users ADD COLUMN bio TEXT;',
      f27: 'Yes',
      f28: '5 minutes',
    },
    timeSpentDelivery: 40,
    timeSpentDevOps: 120,
    comments: [
      {
        id: 'c130',
        author: 'Lisa Anderson',
        role: 'delivery',
        text: 'Schema changes for new profile features. Scripts tested in staging.',
        timestamp: '2025-11-08T10:00:00Z',
        timeSpent: 40,
      },
      {
        id: 'c131',
        author: 'Sophia Garcia',
        role: 'devops',
        text: 'Backup completed. Migration executed successfully. Zero downtime achieved.',
        timestamp: '2025-11-09T14:00:00Z',
        timeSpent: 120,
      },
    ],
    kbStatus: 'completed',
    kbProcessedBy: '1',
    kbProcessedAt: '2025-11-09T15:00:00Z',
  },
  {
    id: '12',
    ticketNumber: 'DVOPS-996',
    type: '5',
    title: 'Security Vulnerability in Node.js Dependency',
    description: 'Critical vulnerability found in outdated Express.js version.',
    status: 'resolved',
    priority: 'critical',
    createdBy: '204',
    assignedTo: '305',
    createdAt: '2025-11-07T08:00:00Z',
    updatedAt: '2025-11-07T17:00:00Z',
    fieldData: {
      f20: 'Vulnerability',
      f21: 'All Node.js Applications',
      f22: 'CVE-2025-12345: Remote code execution vulnerability in Express.js < 4.19.0',
      f23: 'Critical',
    },
    timeSpentDelivery: 60,
    timeSpentDevOps: 300,
    comments: [
      {
        id: 'c140',
        author: 'Kevin Brown',
        role: 'delivery',
        text: 'CRITICAL: Security scan detected vulnerable Express.js version. Need immediate patching.',
        timestamp: '2025-11-07T08:00:00Z',
        timeSpent: 60,
      },
      {
        id: 'c141',
        author: 'Ryan Mitchell',
        role: 'devops',
        text: 'Updated all applications to Express.js 4.19.2. Deployed patches to all environments. Vulnerability resolved.',
        timestamp: '2025-11-07T17:00:00Z',
        timeSpent: 300,
      },
    ],
    kbStatus: 'completed',
    kbProcessedBy: '1',
    kbProcessedAt: '2025-11-07T18:00:00Z',
  },
  {
    id: '13',
    ticketNumber: 'DVOPS-995',
    type: '9',
    title: 'Restore Customer Database from Last Week',
    description: 'Need to restore specific customer records that were accidentally deleted.',
    status: 'resolved',
    priority: 'high',
    createdBy: '2',
    assignedTo: '4',
    createdAt: '2025-11-05T11:00:00Z',
    updatedAt: '2025-11-05T16:00:00Z',
    fieldData: {
      f37: 'customers_db',
      f38: 'Restore',
      f39: '2025-10-29',
      f40: '4 hours',
    },
    timeSpentDelivery: 30,
    timeSpentDevOps: 180,
    comments: [
      {
        id: 'c150',
        author: 'Sarah Johnson',
        role: 'delivery',
        text: 'Accidental deletion of customer records. Need restore from Oct 29 backup.',
        timestamp: '2025-11-05T11:00:00Z',
        timeSpent: 30,
      },
      {
        id: 'c151',
        author: 'Alex Rodriguez',
        role: 'devops',
        text: 'Restored specific records from point-in-time backup. Data verified and validated.',
        timestamp: '2025-11-05T16:00:00Z',
        timeSpent: 180,
      },
    ],
    kbStatus: 'completed',
    kbProcessedBy: '1',
    kbProcessedAt: '2025-11-05T17:00:00Z',
  },
  // October 2025 tickets
  {
    id: '14',
    ticketNumber: 'DVOPS-990',
    type: '1',
    title: 'Deploy Notification Service v3.0.0',
    description: 'Deploy new notification service with push notification support.',
    status: 'resolved',
    priority: 'medium',
    createdBy: '2',
    assignedTo: '5',
    createdAt: '2025-10-25T10:00:00Z',
    updatedAt: '2025-10-25T17:30:00Z',
    fieldData: {
      f1: 'Notification Service',
      f2: 'Production',
      f3: 'release/v3.0.0',
      f4: '2025-10-25',
      f5: 'Rollback to v2.9.5',
    },
    timeSpentDelivery: 40,
    timeSpentDevOps: 210,
    comments: [],
    zohoTicketId: 'ZD-8795',
    kbStatus: 'completed',
    kbProcessedBy: '1',
    kbProcessedAt: '2025-10-26T10:00:00Z',
  },
  {
    id: '15',
    ticketNumber: 'DVOPS-989',
    type: '6',
    title: 'Add Indexes to Orders Table',
    description: 'Performance optimization for order search queries.',
    status: 'closed',
    priority: 'medium',
    createdBy: '201',
    assignedTo: '301',
    createdAt: '2025-10-22T09:00:00Z',
    updatedAt: '2025-10-23T14:00:00Z',
    fieldData: {
      f24: 'orders_db',
      f25: 'Index Optimization',
      f26: 'CREATE INDEX idx_order_date ON orders(order_date);\nCREATE INDEX idx_customer_id ON orders(customer_id);',
      f27: 'Yes',
      f28: '10 minutes',
    },
    timeSpentDelivery: 50,
    timeSpentDevOps: 90,
    comments: [],
    kbStatus: 'completed',
    kbProcessedBy: '101',
    kbProcessedAt: '2025-10-23T15:00:00Z',
  },
  {
    id: '16',
    ticketNumber: 'DVOPS-988',
    type: '8',
    title: 'Alert Setup for Memory Usage on App Servers',
    description: 'Need alerts when memory usage exceeds 85% on application servers.',
    status: 'resolved',
    priority: 'medium',
    createdBy: '202',
    assignedTo: '302',
    createdAt: '2025-10-20T10:00:00Z',
    updatedAt: '2025-10-21T11:00:00Z',
    fieldData: {
      f33: 'app-server-cluster',
      f34: 'Performance',
      f35: 'Memory usage > 85%',
      f36: 'PagerDuty',
    },
    timeSpentDelivery: 20,
    timeSpentDevOps: 60,
    comments: [],
    kbStatus: 'not-needed',
    kbProcessedBy: '1',
    kbProcessedAt: '2025-10-21T12:00:00Z',
  },
  {
    id: '17',
    ticketNumber: 'DVOPS-987',
    type: '2',
    title: 'SSH Access to Production Servers for On-Call Engineer',
    description: 'New on-call engineer needs SSH access for emergency response.',
    status: 'resolved',
    priority: 'high',
    createdBy: '3',
    assignedTo: '303',
    createdAt: '2025-10-18T14:00:00Z',
    updatedAt: '2025-10-18T16:00:00Z',
    fieldData: {
      f6: 'Production Servers',
      f7: 'Admin',
      f8: 'On-call rotation requires emergency access to production systems.',
      f9: 'Temporary (1 month)',
      f10: 'DevOps Manager (devops.manager@company.com)',
    },
    timeSpentDelivery: 15,
    timeSpentDevOps: 60,
    comments: [],
    zohoTicketId: 'ZD-8790',
    kbStatus: 'not-needed',
    kbProcessedBy: '1',
    kbProcessedAt: '2025-10-18T17:00:00Z',
  },
  {
    id: '18',
    ticketNumber: 'DVOPS-986',
    type: '10',
    title: 'DNS Update for New Subdomain',
    description: 'Add DNS records for new API subdomain.',
    status: 'resolved',
    priority: 'medium',
    createdBy: '203',
    assignedTo: '304',
    createdAt: '2025-10-16T09:00:00Z',
    updatedAt: '2025-10-16T15:00:00Z',
    fieldData: {
      f41: 'DNS Change',
      f42: 'api-v2.company.com -> 10.20.30.40',
      f43: 'N/A',
      f44: 'New API version requires separate subdomain for routing.',
    },
    timeSpentDelivery: 25,
    timeSpentDevOps: 45,
    comments: [],
    kbStatus: 'not-needed',
    kbProcessedBy: '101',
    kbProcessedAt: '2025-10-16T16:00:00Z',
  },
  {
    id: '19',
    ticketNumber: 'DVOPS-985',
    type: '3',
    title: 'Redis Cache Server High Memory Usage',
    description: 'Redis cache server memory usage at 95%, affecting performance.',
    status: 'closed',
    priority: 'high',
    createdBy: '2',
    assignedTo: '6',
    createdAt: '2025-10-15T11:00:00Z',
    updatedAt: '2025-10-16T09:30:00Z',
    fieldData: {
      f11: 'prod-redis-01',
      f12: 'Slow Performance',
      f13: 'Major Impact',
      f14: 'Memory usage at 95%, eviction policy causing cache misses.',
      f15: '2025-10-15',
    },
    timeSpentDelivery: 30,
    timeSpentDevOps: 180,
    comments: [],
    zohoTicketId: 'ZD-8780',
    kbStatus: 'completed',
    kbProcessedBy: '1',
    kbProcessedAt: '2025-10-17T09:00:00Z',
  },
  {
    id: '20',
    ticketNumber: 'DVOPS-984',
    type: '7',
    title: 'SSL Certificate for api-staging.company.com',
    description: 'Install SSL certificate for staging API environment.',
    status: 'resolved',
    priority: 'low',
    createdBy: '204',
    assignedTo: '301',
    createdAt: '2025-10-12T10:00:00Z',
    updatedAt: '2025-10-13T14:00:00Z',
    fieldData: {
      f29: 'api-staging.company.com',
      f30: 'Single Domain',
      f31: '2026-10-13',
      f32: "Let's Encrypt",
    },
    timeSpentDelivery: 15,
    timeSpentDevOps: 45,
    comments: [],
    kbStatus: 'not-needed',
    kbProcessedBy: '102',
    kbProcessedAt: '2025-10-13T15:00:00Z',
  },
  {
    id: '21',
    ticketNumber: 'DVOPS-983',
    type: '1',
    title: 'Deploy User Authentication Service v2.3.0',
    description: 'Deploy authentication service with OAuth 2.0 improvements.',
    status: 'resolved',
    priority: 'high',
    createdBy: '205',
    assignedTo: '302',
    createdAt: '2025-10-10T08:00:00Z',
    updatedAt: '2025-10-11T16:00:00Z',
    fieldData: {
      f1: 'Authentication Service',
      f2: 'Production',
      f3: 'release/v2.3.0',
      f4: '2025-10-11',
      f5: 'Rollback to v2.2.8 via Docker image swap',
    },
    timeSpentDelivery: 45,
    timeSpentDevOps: 200,
    comments: [],
    zohoTicketId: 'ZD-8775',
    kbStatus: 'completed',
    kbProcessedBy: '1',
    kbProcessedAt: '2025-10-12T09:00:00Z',
  },
  {
    id: '22',
    ticketNumber: 'DVOPS-982',
    type: '4',
    title: 'Fix Test Stage Failures in Main Pipeline',
    description: 'Unit tests failing intermittently in CI pipeline.',
    status: 'resolved',
    priority: 'high',
    createdBy: '206',
    assignedTo: '303',
    createdAt: '2025-10-08T09:00:00Z',
    updatedAt: '2025-10-09T17:00:00Z',
    fieldData: {
      f16: 'main-app-pipeline',
      f17: '#678',
      f18: 'Test',
      f19: 'Random test failures. Tests pass locally but fail in CI. Possible race condition.',
    },
    timeSpentDelivery: 90,
    timeSpentDevOps: 180,
    comments: [],
    kbStatus: 'completed',
    kbProcessedBy: '101',
    kbProcessedAt: '2025-10-10T09:00:00Z',
  },
  {
    id: '23',
    ticketNumber: 'DVOPS-981',
    type: '9',
    title: 'Weekly Backup Verification Test',
    description: 'Scheduled weekly test of database backup restore procedure.',
    status: 'resolved',
    priority: 'low',
    createdBy: '201',
    assignedTo: '304',
    createdAt: '2025-10-05T10:00:00Z',
    updatedAt: '2025-10-05T15:00:00Z',
    fieldData: {
      f37: 'all_databases',
      f38: 'DR Test',
      f39: '',
      f40: '2 hours',
    },
    timeSpentDelivery: 20,
    timeSpentDevOps: 90,
    comments: [],
    kbStatus: 'not-needed',
    kbProcessedBy: '1',
    kbProcessedAt: '2025-10-05T16:00:00Z',
  },
  {
    id: '24',
    ticketNumber: 'DVOPS-980',
    type: '5',
    title: 'Suspicious Login Attempts from Foreign IPs',
    description: 'Detected multiple failed login attempts from suspicious IP addresses.',
    status: 'resolved',
    priority: 'critical',
    createdBy: '2',
    assignedTo: '305',
    createdAt: '2025-10-02T07:00:00Z',
    updatedAt: '2025-10-02T18:00:00Z',
    fieldData: {
      f20: 'Suspicious Activity',
      f21: 'Authentication System',
      f22: 'Multiple failed login attempts from IPs in China and Russia. Possible brute force attack.',
      f23: 'High',
    },
    timeSpentDelivery: 30,
    timeSpentDevOps: 240,
    comments: [],
    kbStatus: 'completed',
    kbProcessedBy: '1',
    kbProcessedAt: '2025-10-03T09:00:00Z',
  },
  // September 2025 tickets
  {
    id: '25',
    ticketNumber: 'DVOPS-970',
    type: '4',
    title: 'Deployment Pipeline Timeout Issues',
    description: 'Production deployment pipeline timing out during build stage.',
    status: 'resolved',
    priority: 'high',
    createdBy: '3',
    assignedTo: '4',
    createdAt: '2025-09-20T08:00:00Z',
    updatedAt: '2025-09-21T16:00:00Z',
    fieldData: {
      f16: 'prod-deploy-pipeline',
      f17: '#450',
      f18: 'Build',
      f19: 'Build stage timing out after 30 minutes. Docker image build too slow.',
    },
    timeSpentDelivery: 50,
    timeSpentDevOps: 300,
    comments: [],
    zohoTicketId: 'ZD-8765',
    kbStatus: 'completed',
    kbProcessedBy: '1',
    kbProcessedAt: '2025-09-22T10:00:00Z',
  },
  {
    id: '26',
    ticketNumber: 'DVOPS-969',
    type: '6',
    title: 'Cleanup Old Archived Data',
    description: 'Remove archived data older than 7 years per retention policy.',
    status: 'closed',
    priority: 'low',
    createdBy: '202',
    assignedTo: '301',
    createdAt: '2025-09-18T10:00:00Z',
    updatedAt: '2025-09-19T16:00:00Z',
    fieldData: {
      f24: 'archive_db',
      f25: 'Other',
      f26: 'DELETE FROM archived_records WHERE archive_date < "2018-09-01";',
      f27: 'Yes',
      f28: '30 minutes',
    },
    timeSpentDelivery: 25,
    timeSpentDevOps: 120,
    comments: [],
    kbStatus: 'not-needed',
    kbProcessedBy: '101',
    kbProcessedAt: '2025-09-19T17:00:00Z',
  },
  {
    id: '27',
    ticketNumber: 'DVOPS-968',
    type: '8',
    title: 'Dashboard for Application Performance Metrics',
    description: 'Create monitoring dashboard for key application metrics.',
    status: 'resolved',
    priority: 'medium',
    createdBy: '203',
    assignedTo: '302',
    createdAt: '2025-09-15T09:00:00Z',
    updatedAt: '2025-09-17T14:00:00Z',
    fieldData: {
      f33: 'main-application',
      f34: 'Custom Metric',
      f35: 'Multiple metrics: Response time, Error rate, Throughput',
      f36: 'Email',
    },
    timeSpentDelivery: 60,
    timeSpentDevOps: 180,
    comments: [],
    kbStatus: 'completed',
    kbProcessedBy: '102',
    kbProcessedAt: '2025-09-17T15:00:00Z',
  },
  {
    id: '28',
    ticketNumber: 'DVOPS-967',
    type: '1',
    title: 'Deploy Mobile Backend API v3.5.0',
    description: 'Deploy backend API updates for mobile app v2.0.',
    status: 'resolved',
    priority: 'critical',
    createdBy: '204',
    assignedTo: '303',
    createdAt: '2025-09-12T08:00:00Z',
    updatedAt: '2025-09-13T18:00:00Z',
    fieldData: {
      f1: 'Mobile Backend API',
      f2: 'Production',
      f3: 'release/v3.5.0',
      f4: '2025-09-13',
      f5: 'Blue-green deployment with instant rollback',
    },
    timeSpentDelivery: 90,
    timeSpentDevOps: 360,
    comments: [],
    zohoTicketId: 'ZD-8755',
    kbStatus: 'completed',
    kbProcessedBy: '1',
    kbProcessedAt: '2025-09-14T09:00:00Z',
  },
  {
    id: '29',
    ticketNumber: 'DVOPS-966',
    type: '10',
    title: 'VPN Configuration for Remote Office',
    description: 'Setup site-to-site VPN for new remote office location.',
    status: 'resolved',
    priority: 'high',
    createdBy: '205',
    assignedTo: '304',
    createdAt: '2025-09-11T10:00:00Z',
    updatedAt: '2025-09-12T17:00:00Z',
    fieldData: {
      f41: 'VPN Setup',
      f42: 'remote-office-01 -> 192.168.10.0/24',
      f43: 'IPSec/UDP/500,4500',
      f44: 'New remote office needs secure connection to corporate network.',
    },
    timeSpentDelivery: 40,
    timeSpentDevOps: 240,
    comments: [],
    kbStatus: 'completed',
    kbProcessedBy: '1',
    kbProcessedAt: '2025-09-13T09:00:00Z',
  },
  {
    id: '30',
    ticketNumber: 'DVOPS-965',
    type: '2',
    title: 'Database Access for New Application',
    description: 'New microservice needs database access for user data.',
    status: 'resolved',
    priority: 'medium',
    createdBy: '2',
    assignedTo: '5',
    createdAt: '2025-09-10T09:00:00Z',
    updatedAt: '2025-09-10T15:00:00Z',
    fieldData: {
      f6: 'User Database',
      f7: 'Read/Write',
      f8: 'New microservice requires user data access.',
      f9: 'Permanent',
      f10: 'Tech Lead (techlead@company.com)',
    },
    timeSpentDelivery: 25,
    timeSpentDevOps: 90,
    comments: [],
    zohoTicketId: 'ZD-8750',
    kbStatus: 'not-needed',
    kbProcessedBy: '1',
    kbProcessedAt: '2025-09-11T09:00:00Z',
  },
  // August 2025 - Adding more diverse tickets
  {
    id: '31',
    ticketNumber: 'DVOPS-950',
    type: '1',
    title: 'Deploy E-commerce Platform v4.2.0',
    description: 'Major release with new checkout flow.',
    status: 'closed',
    priority: 'critical',
    createdBy: '2',
    assignedTo: '6',
    createdAt: '2025-08-25T07:00:00Z',
    updatedAt: '2025-08-26T18:00:00Z',
    fieldData: {
      f1: 'E-commerce Platform',
      f2: 'Production',
      f3: 'release/v4.2.0',
      f4: '2025-08-26',
      f5: 'Blue-green deployment with instant rollback capability.',
    },
    timeSpentDelivery: 60,
    timeSpentDevOps: 360,
    comments: [],
    zohoTicketId: 'ZD-8730',
    kbStatus: 'completed',
    kbProcessedBy: '1',
    kbProcessedAt: '2025-08-27T10:00:00Z',
  },
  {
    id: '32',
    ticketNumber: 'DVOPS-949',
    type: '3',
    title: 'CDN Edge Servers Returning 503 Errors',
    description: 'Users experiencing intermittent 503 errors from CDN.',
    status: 'resolved',
    priority: 'critical',
    createdBy: '206',
    assignedTo: '301',
    createdAt: '2025-08-23T14:00:00Z',
    updatedAt: '2025-08-24T11:00:00Z',
    fieldData: {
      f11: 'cdn-edge-servers',
      f12: 'Server Down',
      f13: 'Critical Outage',
      f14: 'Edge servers returning 503 Service Unavailable. Origin server health checks failing.',
      f15: '2025-08-23',
    },
    timeSpentDelivery: 45,
    timeSpentDevOps: 420,
    comments: [],
    zohoTicketId: 'ZD-8728',
    kbStatus: 'completed',
    kbProcessedBy: '102',
    kbProcessedAt: '2025-08-24T12:00:00Z',
  },
  {
    id: '33',
    ticketNumber: 'DVOPS-948',
    type: '7',
    title: 'Wildcard SSL for *.apps.company.com',
    description: 'Install wildcard certificate for multiple app subdomains.',
    status: 'resolved',
    priority: 'medium',
    createdBy: '201',
    assignedTo: '302',
    createdAt: '2025-08-20T10:00:00Z',
    updatedAt: '2025-08-21T14:00:00Z',
    fieldData: {
      f29: '*.apps.company.com',
      f30: 'Wildcard',
      f31: '2026-08-21',
      f32: 'DigiCert',
    },
    timeSpentDelivery: 30,
    timeSpentDevOps: 120,
    comments: [],
    kbStatus: 'not-needed',
    kbProcessedBy: '1',
    kbProcessedAt: '2025-08-21T15:00:00Z',
  },
  {
    id: '34',
    ticketNumber: 'DVOPS-947',
    type: '9',
    title: 'Configure Automated Daily Backups for New Database',
    description: 'Setup automated backup schedule for newly provisioned database.',
    status: 'resolved',
    priority: 'high',
    createdBy: '3',
    assignedTo: '303',
    createdAt: '2025-08-18T09:00:00Z',
    updatedAt: '2025-08-19T16:00:00Z',
    fieldData: {
      f37: 'analytics_db',
      f38: 'Backup Schedule Change',
      f39: '',
      f40: '1 hour',
    },
    timeSpentDelivery: 20,
    timeSpentDevOps: 90,
    comments: [],
    kbStatus: 'not-needed',
    kbProcessedBy: '101',
    kbProcessedAt: '2025-08-19T17:00:00Z',
  },
  {
    id: '35',
    ticketNumber: 'DVOPS-946',
    type: '2',
    title: 'Kubernetes Dashboard Access for Development Team',
    description: 'Grant read-only access to K8s dashboard for developers.',
    status: 'resolved',
    priority: 'low',
    createdBy: '202',
    assignedTo: '304',
    createdAt: '2025-08-15T10:00:00Z',
    updatedAt: '2025-08-16T14:00:00Z',
    fieldData: {
      f6: 'Kubernetes Dashboard',
      f7: 'Read Only',
      f8: 'Development team needs visibility into pod status and logs.',
      f9: 'Permanent',
      f10: 'Dev Team Lead (devlead@company.com)',
    },
    timeSpentDelivery: 15,
    timeSpentDevOps: 60,
    comments: [],
    kbStatus: 'not-needed',
    kbProcessedBy: '1',
    kbProcessedAt: '2025-08-16T15:00:00Z',
  },
  {
    id: '36',
    ticketNumber: 'DVOPS-945',
    type: '3',
    title: 'Load Balancer Configuration Issues',
    description: 'Load balancer not distributing traffic evenly across instances.',
    status: 'resolved',
    priority: 'high',
    createdBy: '2',
    assignedTo: '4',
    createdAt: '2025-08-10T10:00:00Z',
    updatedAt: '2025-08-11T14:00:00Z',
    fieldData: {
      f11: 'prod-lb-01',
      f12: 'Other',
      f13: 'Major Impact',
      f14: 'Traffic distribution showing 80/20 split instead of even distribution.',
      f15: '2025-08-10',
    },
    timeSpentDelivery: 35,
    timeSpentDevOps: 200,
    comments: [],
    zohoTicketId: 'ZD-8720',
    kbStatus: 'completed',
    kbProcessedBy: '1',
    kbProcessedAt: '2025-08-12T09:00:00Z',
  },
  {
    id: '37',
    ticketNumber: 'DVOPS-944',
    type: '4',
    title: 'Docker Build Cache Issues Slowing Pipeline',
    description: 'Docker builds not utilizing layer cache, causing slow builds.',
    status: 'resolved',
    priority: 'medium',
    createdBy: '203',
    assignedTo: '305',
    createdAt: '2025-08-08T09:00:00Z',
    updatedAt: '2025-08-09T15:00:00Z',
    fieldData: {
      f16: 'docker-build-pipeline',
      f17: '#598',
      f18: 'Build',
      f19: 'Docker builds taking 15+ minutes. Layer caching not working properly.',
    },
    timeSpentDelivery: 40,
    timeSpentDevOps: 150,
    comments: [],
    kbStatus: 'completed',
    kbProcessedBy: '102',
    kbProcessedAt: '2025-08-09T16:00:00Z',
  },
  {
    id: '38',
    ticketNumber: 'DVOPS-943',
    type: '6',
    title: 'Partition Large Logs Table',
    description: 'Implement table partitioning for performance on large logs table.',
    status: 'resolved',
    priority: 'medium',
    createdBy: '204',
    assignedTo: '301',
    createdAt: '2025-08-05T10:00:00Z',
    updatedAt: '2025-08-07T16:00:00Z',
    fieldData: {
      f24: 'logs_db',
      f25: 'Performance Tuning',
      f26: 'ALTER TABLE application_logs PARTITION BY RANGE (log_date);',
      f27: 'Yes',
      f28: '2 hours',
    },
    timeSpentDelivery: 90,
    timeSpentDevOps: 300,
    comments: [],
    kbStatus: 'completed',
    kbProcessedBy: '1',
    kbProcessedAt: '2025-08-08T09:00:00Z',
  },
  {
    id: '39',
    ticketNumber: 'DVOPS-942',
    type: '10',
    title: 'Update Firewall Rules for Microservices Communication',
    description: 'Allow inter-service communication for new microservices.',
    status: 'resolved',
    priority: 'high',
    createdBy: '205',
    assignedTo: '302',
    createdAt: '2025-08-03T09:00:00Z',
    updatedAt: '2025-08-04T14:00:00Z',
    fieldData: {
      f41: 'Firewall Rule',
      f42: '10.0.1.0/24 -> 10.0.2.0/24',
      f43: 'TCP/8080,8443',
      f44: 'New microservices need to communicate for distributed transactions.',
    },
    timeSpentDelivery: 30,
    timeSpentDevOps: 90,
    comments: [],
    kbStatus: 'not-needed',
    kbProcessedBy: '101',
    kbProcessedAt: '2025-08-04T15:00:00Z',
  },
  {
    id: '40',
    ticketNumber: 'DVOPS-941',
    type: '5',
    title: 'Update Security Groups After Audit',
    description: 'Remediate security group findings from quarterly audit.',
    status: 'resolved',
    priority: 'high',
    createdBy: '206',
    assignedTo: '303',
    createdAt: '2025-08-01T08:00:00Z',
    updatedAt: '2025-08-02T17:00:00Z',
    fieldData: {
      f20: 'Compliance Issue',
      f21: 'AWS Security Groups',
      f22: 'Audit found overly permissive security groups. Need to implement least privilege.',
      f23: 'High',
    },
    timeSpentDelivery: 60,
    timeSpentDevOps: 240,
    comments: [],
    kbStatus: 'completed',
    kbProcessedBy: '1',
    kbProcessedAt: '2025-08-03T09:00:00Z',
  },
  // July 2025
  {
    id: '41',
    ticketNumber: 'DVOPS-930',
    type: '4',
    title: 'CI Pipeline Security Scan Failing',
    description: 'Security vulnerability scan blocking all deployments.',
    status: 'resolved',
    priority: 'critical',
    createdBy: '3',
    assignedTo: '5',
    createdAt: '2025-07-20T08:00:00Z',
    updatedAt: '2025-07-21T17:00:00Z',
    fieldData: {
      f16: 'security-scan-pipeline',
      f17: '#520',
      f18: 'Other',
      f19: 'Vulnerability scanner detecting false positives, blocking all builds.',
    },
    timeSpentDelivery: 45,
    timeSpentDevOps: 280,
    comments: [],
    zohoTicketId: 'ZD-8700',
    kbStatus: 'completed',
    kbProcessedBy: '1',
    kbProcessedAt: '2025-07-22T10:00:00Z',
  },
  {
    id: '42',
    ticketNumber: 'DVOPS-929',
    type: '1',
    title: 'Hotfix Deployment for Payment Gateway Bug',
    description: 'Critical bug fix for payment processing error.',
    status: 'resolved',
    priority: 'critical',
    createdBy: '201',
    assignedTo: '304',
    createdAt: '2025-07-18T15:00:00Z',
    updatedAt: '2025-07-18T18:00:00Z',
    fieldData: {
      f1: 'Payment Gateway',
      f2: 'Production',
      f3: 'hotfix/payment-fix-v1.4.1',
      f4: '2025-07-18',
      f5: 'Quick rollback to v1.4.0 if issues occur',
    },
    timeSpentDelivery: 90,
    timeSpentDevOps: 180,
    comments: [],
    zohoTicketId: 'ZD-8698',
    kbStatus: 'completed',
    kbProcessedBy: '102',
    kbProcessedAt: '2025-07-19T09:00:00Z',
  },
  {
    id: '43',
    ticketNumber: 'DVOPS-928',
    type: '8',
    title: 'Setup Error Rate Monitoring for Payment Service',
    description: 'Monitor payment service error rates and alert on anomalies.',
    status: 'resolved',
    priority: 'high',
    createdBy: '202',
    assignedTo: '301',
    createdAt: '2025-07-15T10:00:00Z',
    updatedAt: '2025-07-16T14:00:00Z',
    fieldData: {
      f33: 'payment-service',
      f34: 'Error Rate',
      f35: 'Error rate > 2% over 5 minute window',
      f36: 'PagerDuty',
    },
    timeSpentDelivery: 25,
    timeSpentDevOps: 90,
    comments: [],
    kbStatus: 'not-needed',
    kbProcessedBy: '1',
    kbProcessedAt: '2025-07-16T15:00:00Z',
  },
  {
    id: '44',
    ticketNumber: 'DVOPS-927',
    type: '3',
    title: 'Kubernetes Cluster Nodes Running Out of Disk Space',
    description: 'Worker nodes showing 95% disk usage, pods being evicted.',
    status: 'resolved',
    priority: 'critical',
    createdBy: '203',
    assignedTo: '302',
    createdAt: '2025-07-12T08:00:00Z',
    updatedAt: '2025-07-13T16:00:00Z',
    fieldData: {
      f11: 'k8s-worker-nodes',
      f12: 'Storage Full',
      f13: 'Critical Outage',
      f14: 'Docker images and container logs consuming all disk space.',
      f15: '2025-07-12',
    },
    timeSpentDelivery: 40,
    timeSpentDevOps: 360,
    comments: [],
    zohoTicketId: 'ZD-8695',
    kbStatus: 'completed',
    kbProcessedBy: '1',
    kbProcessedAt: '2025-07-14T09:00:00Z',
  },
  {
    id: '45',
    ticketNumber: 'DVOPS-926',
    type: '6',
    title: 'Archive Old Transaction Data',
    description: 'Move transaction data older than 3 years to archive database.',
    status: 'resolved',
    priority: 'low',
    createdBy: '204',
    assignedTo: '303',
    createdAt: '2025-07-10T09:00:00Z',
    updatedAt: '2025-07-12T16:00:00Z',
    fieldData: {
      f24: 'transactions_db',
      f25: 'Other',
      f26: 'INSERT INTO archive_db.transactions SELECT * FROM transactions WHERE transaction_date < "2022-07-01";',
      f27: 'Yes',
      f28: '4 hours',
    },
    timeSpentDelivery: 30,
    timeSpentDevOps: 240,
    comments: [],
    kbStatus: 'not-needed',
    kbProcessedBy: '101',
    kbProcessedAt: '2025-07-13T09:00:00Z',
  },
  {
    id: '46',
    ticketNumber: 'DVOPS-925',
    type: '2',
    title: 'S3 Bucket Access for Data Analytics',
    description: 'Analytics team needs access to data lake S3 buckets.',
    status: 'resolved',
    priority: 'medium',
    createdBy: '2',
    assignedTo: '6',
    createdAt: '2025-07-05T09:00:00Z',
    updatedAt: '2025-07-05T16:00:00Z',
    fieldData: {
      f6: 'S3 Data Lake Buckets',
      f7: 'Read Only',
      f8: 'Analytics team needs to access historical data for reporting.',
      f9: 'Permanent',
      f10: 'Analytics Manager (analytics@company.com)',
    },
    timeSpentDelivery: 20,
    timeSpentDevOps: 75,
    comments: [],
    zohoTicketId: 'ZD-8690',
    kbStatus: 'not-needed',
    kbProcessedBy: '1',
    kbProcessedAt: '2025-07-06T09:00:00Z',
  },
  // June 2025
  {
    id: '47',
    ticketNumber: 'DVOPS-910',
    type: '1',
    title: 'Deploy Search Service v2.5.0',
    description: 'Deploy improved search with filters and sorting.',
    status: 'closed',
    priority: 'high',
    createdBy: '2',
    assignedTo: '4',
    createdAt: '2025-06-25T10:00:00Z',
    updatedAt: '2025-06-26T15:00:00Z',
    fieldData: {
      f1: 'Search Service',
      f2: 'Production',
      f3: 'release/v2.5.0',
      f4: '2025-06-26',
      f5: 'Rollback using previous container version.',
    },
    timeSpentDelivery: 40,
    timeSpentDevOps: 190,
    comments: [],
    zohoTicketId: 'ZD-8670',
    kbStatus: 'completed',
    kbProcessedBy: '1',
    kbProcessedAt: '2025-06-27T09:00:00Z',
  },
  {
    id: '48',
    ticketNumber: 'DVOPS-909',
    type: '7',
    title: 'Multi-Domain SSL Certificate Installation',
    description: 'Install SSL certificate covering multiple company domains.',
    status: 'resolved',
    priority: 'medium',
    createdBy: '205',
    assignedTo: '305',
    createdAt: '2025-06-22T10:00:00Z',
    updatedAt: '2025-06-23T14:00:00Z',
    fieldData: {
      f29: 'company.com, www.company.com, api.company.com',
      f30: 'Multi-Domain',
      f31: '2026-06-23',
      f32: 'Sectigo',
    },
    timeSpentDelivery: 30,
    timeSpentDevOps: 120,
    comments: [],
    kbStatus: 'not-needed',
    kbProcessedBy: '102',
    kbProcessedAt: '2025-06-23T15:00:00Z',
  },
  {
    id: '49',
    ticketNumber: 'DVOPS-908',
    type: '10',
    title: 'Load Balancer Rules for New Service',
    description: 'Configure load balancer routing for new microservice.',
    status: 'resolved',
    priority: 'high',
    createdBy: '206',
    assignedTo: '304',
    createdAt: '2025-06-20T09:00:00Z',
    updatedAt: '2025-06-21T14:00:00Z',
    fieldData: {
      f41: 'Load Balancer',
      f42: '/api/v2/* -> new-service-cluster',
      f43: 'HTTP/80, HTTPS/443',
      f44: 'Route API v2 traffic to new service cluster.',
    },
    timeSpentDelivery: 35,
    timeSpentDevOps: 150,
    comments: [],
    kbStatus: 'completed',
    kbProcessedBy: '1',
    kbProcessedAt: '2025-06-21T15:00:00Z',
  },
  {
    id: '50',
    ticketNumber: 'DVOPS-907',
    type: '9',
    title: 'Disaster Recovery Drill Execution',
    description: 'Quarterly DR drill to test backup recovery procedures.',
    status: 'resolved',
    priority: 'high',
    createdBy: '201',
    assignedTo: '301',
    createdAt: '2025-06-18T08:00:00Z',
    updatedAt: '2025-06-19T17:00:00Z',
    fieldData: {
      f37: 'all_critical_systems',
      f38: 'DR Test',
      f39: '',
      f40: '8 hours',
    },
    timeSpentDelivery: 120,
    timeSpentDevOps: 480,
    comments: [],
    kbStatus: 'completed',
    kbProcessedBy: '1',
    kbProcessedAt: '2025-06-20T09:00:00Z',
  },
  {
    id: '51',
    ticketNumber: 'DVOPS-906',
    type: '5',
    title: 'Implement MFA for Production Access',
    description: 'Security requirement: Enable MFA for all production system access.',
    status: 'resolved',
    priority: 'critical',
    createdBy: '3',
    assignedTo: '302',
    createdAt: '2025-06-15T08:00:00Z',
    updatedAt: '2025-06-18T16:00:00Z',
    fieldData: {
      f20: 'Compliance Issue',
      f21: 'All Production Systems',
      f22: 'Security audit requires MFA for all privileged access to production.',
      f23: 'Critical',
    },
    timeSpentDelivery: 90,
    timeSpentDevOps: 420,
    comments: [],
    kbStatus: 'completed',
    kbProcessedBy: '1',
    kbProcessedAt: '2025-06-19T09:00:00Z',
  },
  {
    id: '52',
    ticketNumber: 'DVOPS-905',
    type: '3',
    title: 'Elasticsearch Cluster Degraded Performance',
    description: 'Search queries taking 10x longer than normal.',
    status: 'resolved',
    priority: 'critical',
    createdBy: '2',
    assignedTo: '5',
    createdAt: '2025-06-10T11:00:00Z',
    updatedAt: '2025-06-12T16:00:00Z',
    fieldData: {
      f11: 'prod-elasticsearch-cluster',
      f12: 'Slow Performance',
      f13: 'Critical Outage',
      f14: 'Query performance degraded after index size growth. Sharding issues.',
      f15: '2025-06-10',
    },
    timeSpentDelivery: 50,
    timeSpentDevOps: 420,
    comments: [],
    zohoTicketId: 'ZD-8665',
    kbStatus: 'completed',
    kbProcessedBy: '1',
    kbProcessedAt: '2025-06-13T10:00:00Z',
  },
];

// Mock Knowledge Base - Expanded with comprehensive solutions
export const mockKnowledgeBase: KnowledgeBaseItem[] = [
  {
    id: 'kb1',
    title: 'Slow API Performance Due to Database Connection Pool Exhaustion',
    solution: `**Problem**: Application experiencing slow response times due to database connection pool exhaustion.

**Solution Steps**:
1. Check current connection pool size and active connections
2. Identify connection leaks in application code
3. Increase max connections (temporary fix)
4. Implement connection pooling best practices:
   - Use connection.close() in finally blocks
   - Set appropriate connection timeout values
   - Monitor connection usage patterns
5. Consider implementing connection pool monitoring

**Prevention**: 
- Regular code reviews for proper connection handling
- Implement automated connection leak detection
- Set up alerts for connection pool usage > 80%`,
    ticketType: '3',
    similarity: 0.95,
  },
  {
    id: 'kb2',
    title: 'iOS Build Failing - CocoaPods Dependency Issues',
    solution: `**Problem**: iOS build pipeline failing due to CocoaPods dependency conflicts.

**Solution Steps**:
1. Run \`pod repo update\` to update CocoaPods repository
2. Delete Podfile.lock and Pods directory
3. Run \`pod install\` to reinstall dependencies
4. Check for version conflicts in Podfile
5. Update pod versions to compatible releases
6. Clear Xcode derived data if issues persist

**Common Causes**:
- Outdated pod repository
- Version conflicts between dependencies
- Corrupted pod cache

**Prevention**:
- Lock pod versions in Podfile
- Regular dependency updates during maintenance windows`,
    ticketType: '4',
    similarity: 0.92,
  },
  {
    id: 'kb3',
    title: 'Production Deployment Best Practices',
    solution: `**Pre-Deployment Checklist**:
- [ ] All tests passing in staging environment
- [ ] Rollback plan documented and tested
- [ ] Database migrations are backward compatible
- [ ] Team member on standby during deployment
- [ ] Monitoring dashboards ready
- [ ] Stakeholders notified of deployment window

**Deployment Steps**:
1. Enable maintenance mode (if applicable)
2. Create backup/snapshot
3. Execute deployment
4. Run smoke tests
5. Monitor error rates and performance
6. Gradually route traffic (blue-green/canary)

**Post-Deployment**:
- Monitor for 24 hours
- Document any issues encountered
- Update runbooks if needed`,
    ticketType: '1',
    similarity: 0.88,
  },
  {
    id: 'kb4',
    title: 'Database Connection Pool Sizing Guidelines',
    solution: `**Optimal Pool Size Calculation**:
- Formula: connections = ((core_count * 2) + effective_spindle_count)
- For cloud databases: Start with 10-20 connections per application instance
- Monitor and adjust based on actual usage

**Configuration Best Practices**:
1. Set minimum pool size to handle baseline load
2. Set maximum to prevent resource exhaustion
3. Configure connection timeout (30-60 seconds)
4. Enable connection validation
5. Set idle timeout for unused connections

**Monitoring Metrics**:
- Active connections
- Wait time for connections
- Connection creation rate
- Connection errors`,
    ticketType: '3',
    similarity: 0.87,
  },
  {
    id: 'kb5',
    title: 'SSL Certificate Renewal Process',
    solution: `**Timeline**:
- Start renewal 30 days before expiration
- Complete at least 7 days before expiration

**Steps**:
1. Generate new CSR (Certificate Signing Request)
2. Submit CSR to Certificate Authority
3. Complete domain validation
4. Download certificate files (cert, chain, private key)
5. Test certificate locally
6. Schedule installation during maintenance window
7. Install on all servers/load balancers
8. Verify SSL configuration with SSL Labs
9. Update certificate monitoring
10. Document expiration date

**Automation**: Consider using Let's Encrypt with auto-renewal for non-production environments.`,
    ticketType: '7',
    similarity: 0.93,
  },
  {
    id: 'kb6',
    title: 'Kubernetes Pod Eviction Due to Disk Pressure',
    solution: `**Immediate Actions**:
1. Identify nodes with high disk usage: \`kubectl describe nodes\`
2. Clean up unused Docker images: \`docker system prune -a\`
3. Remove old logs: \`journalctl --vacuum-time=3d\`
4. Clear container logs: \`truncate -s 0 /var/log/containers/*\`

**Permanent Solutions**:
1. Implement log rotation policy
2. Configure Docker log drivers (json-file with max-size)
3. Use external log aggregation (ELK, CloudWatch)
4. Set up automated cleanup jobs
5. Increase disk size on worker nodes
6. Monitor disk usage with alerts

**Prevention**: 
- Configure pod resource limits
- Implement log aggregation early
- Regular disk usage monitoring`,
    ticketType: '3',
    similarity: 0.91,
  },
  {
    id: 'kb7',
    title: 'CI/CD Pipeline Build Timeout Resolution',
    solution: `**Common Causes**:
1. Docker build not using layer cache
2. Large dependency downloads
3. Inefficient build process
4. Insufficient build resources

**Solutions**:
1. **Optimize Docker Build**:
   - Order Dockerfile instructions by change frequency
   - Use multi-stage builds
   - Leverage build cache
   - Use \`.dockerignore\` file

2. **Dependency Optimization**:
   - Cache dependencies between builds
   - Use dependency proxy/mirror
   - Lock dependency versions

3. **Resource Allocation**:
   - Increase build timeout limit
   - Use larger build machines
   - Parallelize independent build steps

4. **Build Process**:
   - Remove unnecessary build steps
   - Optimize test execution
   - Use incremental builds`,
    ticketType: '4',
    similarity: 0.89,
  },
  {
    id: 'kb8',
    title: 'Redis High Memory Usage Troubleshooting',
    solution: `**Diagnosis**:
1. Check current memory usage: \`redis-cli INFO memory\`
2. Analyze key distribution: \`redis-cli --bigkeys\`
3. Review eviction policy: \`CONFIG GET maxmemory-policy\`
4. Monitor key expiration

**Solutions**:
1. **Immediate**:
   - Increase maxmemory limit
   - Change eviction policy (allkeys-lru recommended)
   - Flush unused databases

2. **Long-term**:
   - Implement key expiration (TTL) for all keys
   - Review caching strategy
   - Consider Redis Cluster for horizontal scaling
   - Monitor memory usage trends
   - Optimize data structures

**Prevention**:
- Set TTL on all cached items
- Use appropriate eviction policy
- Regular memory usage review
- Capacity planning based on growth`,
    ticketType: '3',
    similarity: 0.90,
  },
  {
    id: 'kb9',
    title: 'Access Request Processing Workflow',
    solution: `**Validation Steps**:
1. Verify manager approval (email, ticket, or signature)
2. Check user's current access levels
3. Validate business justification
4. Confirm compliance with security policies

**Implementation**:
1. Create/modify user account
2. Apply least privilege principle
3. Set access expiration for temporary requests
4. Document in access control system
5. Notify user of access details
6. Update access matrix

**Follow-up**:
- For temporary access: Set calendar reminder for revocation
- For permanent access: Include in quarterly access review
- Document any exceptions

**Security Considerations**:
- Production access requires additional approval
- Admin access requires security team sign-off
- All access changes must be logged`,
    ticketType: '2',
    similarity: 0.86,
  },
  {
    id: 'kb10',
    title: 'Firewall Rule Change Management',
    solution: `**Pre-Change**:
1. Document business justification
2. Identify source and destination
3. Specify ports and protocols
4. Get security team approval
5. Review impact on existing rules
6. Plan rollback procedure

**Implementation**:
1. Test in non-production first
2. Document current configuration
3. Apply changes during change window
4. Verify connectivity
5. Test affected applications
6. Monitor for unexpected issues

**Post-Change**:
1. Update network documentation
2. Update firewall rule inventory
3. Document in change log
4. Set review date for temporary rules

**Best Practices**:
- Use descriptive rule names
- Include expiration dates for temporary rules
- Regular rule audit and cleanup
- Document rule purpose`,
    ticketType: '10',
    similarity: 0.84,
  },
  {
    id: 'kb11',
    title: 'Database Schema Migration Best Practices',
    solution: `**Planning**:
1. Design backward-compatible migrations
2. Test thoroughly in lower environments
3. Create rollback scripts
4. Estimate execution time and downtime
5. Plan for large table migrations (pt-online-schema-change)

**Execution**:
1. Take full backup before migration
2. Enable maintenance mode if needed
3. Run migration with monitoring
4. Verify data integrity
5. Update application if needed
6. Test application functionality

**Large Table Strategies**:
- Use online schema change tools
- Consider phased migrations
- Schedule during low-traffic periods
- Implement batched updates

**Rollback Plan**:
- Test rollback procedure
- Keep rollback scripts ready
- Document dependencies`,
    ticketType: '6',
    similarity: 0.88,
  },
  {
    id: 'kb12',
    title: 'Security Incident Response Procedure',
    solution: `**Severity Assessment**:
- Critical: Active breach or data exposure
- High: Vulnerability with high exploitability
- Medium: Vulnerability with mitigations in place
- Low: Theoretical or low-impact issues

**Immediate Actions (Critical/High)**:
1. Isolate affected systems
2. Engage security team and management
3. Preserve evidence and logs
4. Document timeline

**Investigation**:
1. Identify scope and impact
2. Determine root cause
3. Review access logs
4. Check for data exfiltration

**Remediation**:
1. Apply security patches
2. Rotate credentials
3. Update firewall rules
4. Implement additional monitoring

**Post-Incident**:
1. Conduct root cause analysis
2. Update security documentation
3. Schedule training if needed
4. Implement preventive measures`,
    ticketType: '5',
    similarity: 0.92,
  },
  {
    id: 'kb13',
    title: 'Backup and Restore Validation Process',
    solution: `**Regular Testing Schedule**:
- Daily backups: Weekly restore test
- Weekly backups: Monthly restore test
- Monthly backups: Quarterly restore test

**Validation Steps**:
1. Select random backup point
2. Restore to isolated environment
3. Verify data integrity
4. Check application connectivity
5. Run data validation queries
6. Test application functionality
7. Document results

**Metrics to Track**:
- Backup completion success rate
- Backup size and duration
- Restore time (RTO)
- Data integrity validation results

**Automation**:
- Automated backup verification
- Restore test automation
- Alert on backup failures
- Dashboard for backup health`,
    ticketType: '9',
    similarity: 0.87,
  },
  {
    id: 'kb14',
    title: 'Load Balancer Health Check Configuration',
    solution: `**Health Check Types**:
1. TCP check (basic connectivity)
2. HTTP/HTTPS check (application health)
3. Custom health endpoint

**Configuration Parameters**:
- Interval: 10-30 seconds
- Timeout: 5-10 seconds
- Unhealthy threshold: 2-3 failures
- Healthy threshold: 2-3 successes

**Best Practices**:
1. Create dedicated health endpoint
2. Check critical dependencies (DB, cache)
3. Return appropriate status codes
4. Include service version in response
5. Log health check failures
6. Monitor health check metrics

**Troubleshooting**:
- Slow health checks: Optimize endpoint
- Flapping status: Adjust thresholds
- False positives: Review endpoint logic`,
    ticketType: '3',
    similarity: 0.85,
  },
  {
    id: 'kb15',
    title: 'Monitoring Alert Threshold Configuration',
    solution: `**Setting Thresholds**:
1. Baseline normal behavior (1-2 weeks)
2. Calculate mean and standard deviation
3. Set threshold at mean + (2-3 * std dev)
4. Adjust based on business requirements

**Alert Fatigue Prevention**:
- Use warning and critical levels
- Implement alert aggregation
- Set appropriate evaluation periods
- Use anomaly detection for variable metrics

**Response Time Guidelines**:
- Critical (15 min): Page on-call
- High (1 hour): Create ticket, notify team
- Medium (4 hours): Create ticket
- Low (24 hours): Track for trend analysis

**Alert Quality Metrics**:
- False positive rate (<10%)
- Mean time to acknowledge
- Mean time to resolution
- Alert actionability`,
    ticketType: '8',
    similarity: 0.86,
  },
];

// Helper function to get ticket type by ID
export function getTicketType(typeId: string): TicketType | undefined {
  return mockTicketTypes.find(t => t.id === typeId);
}

// Helper function to get user by ID
export function getUser(userId: string): User | undefined {
  return mockUsers.find(u => u.id === userId);
}

// Helper function to get client by ID
export function getClient(clientId: string): Client | undefined {
  return mockClients.find(c => c.id === clientId);
}

// Helper function to get team by ID
export function getTeam(teamId: string): Team | undefined {
  return mockTeams.find(t => t.id === teamId);
}

// Helper function to auto-detect ticket type based on description
export function detectTicketType(description: string): string {
  const lowerDesc = description.toLowerCase();
  
  // Score each ticket type based on keywords
  const scores = mockTicketTypes.map(type => {
    const typeDesc = type.description.toLowerCase();
    const typeKeywords = [...typeDesc.split(' '), ...type.name.toLowerCase().split(' ')];
    
    let score = 0;
    typeKeywords.forEach(keyword => {
      if (lowerDesc.includes(keyword)) {
        score += 1;
      }
    });
    
    return { typeId: type.id, score, name: type.name };
  });
  
  // Sort by score and return the highest
  scores.sort((a, b) => b.score - a.score);
  
  return scores[0]?.score > 0 ? scores[0].typeId : mockTicketTypes[0].id;
}

// Helper function to get similar tickets from knowledge base
export function getSimilarTickets(description: string, typeId: string): KnowledgeBaseItem[] {
  return mockKnowledgeBase
    .filter(kb => kb.ticketType === typeId)
    .sort((a, b) => b.similarity - a.similarity)
    .slice(0, 3);
}

// Helper function to get next DevOps team member for rotation
let lastAssignedIndex = 0;
export function getNextDevOpsAssignment(): string {
  const devOpsUsers = mockUsers.filter(u => u.role === 'devops');
  const assignedUser = devOpsUsers[lastAssignedIndex % devOpsUsers.length];
  lastAssignedIndex++;
  return assignedUser.id;
}

// Helper function to filter tickets by status
export function getTicketsByStatus(status: string): Ticket[] {
  return mockTickets.filter(t => t.status === status);
}

// Helper function to filter tickets by priority
export function getTicketsByPriority(priority: string): Ticket[] {
  return mockTickets.filter(t => t.priority === priority);
}

// Helper function to filter tickets by user
export function getTicketsByUser(userId: string): Ticket[] {
  return mockTickets.filter(t => t.createdBy === userId || t.assignedTo === userId);
}

// Helper function to get tickets created in date range
export function getTicketsByDateRange(startDate: string, endDate: string): Ticket[] {
  return mockTickets.filter(t => {
    const ticketDate = new Date(t.createdAt);
    return ticketDate >= new Date(startDate) && ticketDate <= new Date(endDate);
  });
}

// Helper function to calculate ticket metrics
export function getTicketMetrics() {
  const total = mockTickets.length;
  const open = mockTickets.filter(t => t.status === 'open').length;
  const inProgress = mockTickets.filter(t => t.status === 'in-progress').length;
  const resolved = mockTickets.filter(t => t.status === 'resolved').length;
  const closed = mockTickets.filter(t => t.status === 'closed').length;
  
  const avgTimeSpent = mockTickets.reduce((acc, t) => 
    acc + t.timeSpentDelivery + t.timeSpentDevOps, 0) / total;
  
  return {
    total,
    open,
    inProgress,
    resolved,
    closed,
    avgTimeSpent: Math.round(avgTimeSpent),
  };
}
