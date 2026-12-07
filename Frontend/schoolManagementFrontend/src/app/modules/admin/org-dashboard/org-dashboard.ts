import { CommonModule } from '@angular/common';
import { Component, signal } from '@angular/core';

@Component({
  selector: 'app-org-dashboard',
  imports: [CommonModule],
  templateUrl: './org-dashboard.html',
  styleUrl: './org-dashboard.css',
})
export class OrgDashboard {
  // Signals mapping system scorecards datasets
  metricsCards = signal([
    { label: 'Active Branches', count: '6', icon: 'bi bi-buildings-fill', color: '#2563eb', bg: 'rgba(37,99,235,0.08)' },
    { label: 'Total Enrolled Students', count: '4,850', icon: 'bi bi-mortarboard-fill', color: '#10b981', bg: 'rgba(16,185,129,0.08)' },
    { label: 'Active Faculty Nodes', count: '320', icon: 'bi bi-person-workspace', color: '#f59e0b', bg: 'rgba(245,158,11,0.08)' },
    { label: 'System Compliance Rate', count: '98%', icon: 'bi bi-shield-fill-check', color: '#8b5cf6', bg: 'rgba(139,92,246,0.08)' }
  ]);

  branchPipelines = signal([
    { code: 'SCH-DEL-01', name: 'Trust Academy - North Campus', location: 'Delhi Metro Region', strength: '1,250 Students', tier: 'Enterprise Tier', health: 'Optimal' },
    { code: 'SCH-MUM-04', name: 'Trust Academy - High Rise Campus', location: 'Mumbai Coast Side', strength: '980 Students', tier: 'Standard Plan', health: 'Optimal' },
    { code: 'SCH-BLR-02', name: 'Trust Secondary Tech Hub', location: 'Silicon Valley Campus', strength: '1,620 Students', tier: 'Enterprise Tier', health: 'Optimal' },
    { code: 'SCH-CCU-09', name: 'Trust Primary Preparatory', location: 'Kolkata East Block', strength: '1,000 Students', tier: 'Basic Plan', health: 'Maintenance' }
  ]);
}
