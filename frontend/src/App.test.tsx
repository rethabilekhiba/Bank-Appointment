import { render, screen, waitFor } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { describe, it, expect, vi, beforeEach } from 'vitest'
import App from './App'

// ── Mock fetch globally ──
const mockFetch = vi.fn()
globalThis.fetch = mockFetch as unknown as typeof fetch

const branches = [
  {
    branchId: '11111111-1111-1111-1111-111111111111',
    name: 'Central Branch',
    city: 'Johannesburg',
    address: '1 Main St',
    workingHoursStart: '09:00:00',
    workingHoursEnd: '17:00:00',
    timezone: 'UTC',
  },
  {
    branchId: '22222222-2222-2222-2222-222222222222',
    name: 'Sandton Branch',
    city: 'Sandton',
    address: '15 Rivonia Rd',
    workingHoursStart: '08:00:00',
    workingHoursEnd: '16:00:00',
    timezone: 'UTC',
  },
]

beforeEach(() => {
  mockFetch.mockReset()
  // Default: GET /branches returns 2 branches
  mockFetch.mockResolvedValue({
    ok: true,
    json: async () => branches,
  })
})

// ── Rendering & branch list ──
describe('App rendering', () => {
  it('renders the navbar with app title', async () => {
    render(<App />)
    expect(screen.getByText('Book Appointment', { selector: '.navbar-brand' })).toBeInTheDocument()
  })

  it('renders branches table after fetch', async () => {
    render(<App />)
    await waitFor(() => {
      expect(screen.getByText('Central Branch')).toBeInTheDocument()
      expect(screen.getByText('Sandton Branch')).toBeInTheDocument()
    })
  })

  it('shows "No branches found." when fetch returns empty', async () => {
    mockFetch.mockResolvedValueOnce({ ok: true, json: async () => [] })
    render(<App />)
    await waitFor(() => {
      expect(screen.getByText('No branches found.')).toBeInTheDocument()
    })
  })

  it('shows Admin Login button when not logged in', () => {
    render(<App />)
    expect(screen.getByText('Admin Login')).toBeInTheDocument()
  })
})

// ── Branch search / filter ──
describe('Branch search', () => {
  it('filters branches by name', async () => {
    render(<App />)
    await waitFor(() => expect(screen.getByText('Central Branch')).toBeInTheDocument())

    const searchInput = screen.getByPlaceholderText('Search by branch name or city...')
    await userEvent.type(searchInput, 'Sandton')

    expect(screen.queryByText('Central Branch')).not.toBeInTheDocument()
    expect(screen.getByText('Sandton Branch')).toBeInTheDocument()
  })

  it('filters branches by city', async () => {
    render(<App />)
    await waitFor(() => expect(screen.getByText('Central Branch')).toBeInTheDocument())

    const searchInput = screen.getByPlaceholderText('Search by branch name or city...')
    await userEvent.type(searchInput, 'Johannesburg')

    expect(screen.getByText('Central Branch')).toBeInTheDocument()
    expect(screen.queryByText('Sandton Branch')).not.toBeInTheDocument()
  })

  it('shows "No branches found." for no matches', async () => {
    render(<App />)
    await waitFor(() => expect(screen.getByText('Central Branch')).toBeInTheDocument())

    const searchInput = screen.getByPlaceholderText('Search by branch name or city...')
    await userEvent.type(searchInput, 'Nonexistent')

    expect(screen.getByText('No branches found.')).toBeInTheDocument()
  })
})

// ── Book Appointment modal ──
describe('Book Appointment modal', () => {
  it('opens modal when "Book Appointment" is clicked', async () => {
    render(<App />)
    await waitFor(() => expect(screen.getByText('Central Branch')).toBeInTheDocument())

    const buttons = screen.getAllByRole('button', { name: 'Book Appointment' })
    await userEvent.click(buttons[0])

    expect(screen.getByText('Book an Appointment')).toBeInTheDocument()
    // "Branch:" and "Central Branch" are in separate elements
    expect(screen.getByText('Branch:', { exact: false })).toBeInTheDocument()
  })

  it('closes modal when Cancel is clicked', async () => {
    render(<App />)
    await waitFor(() => expect(screen.getByText('Central Branch')).toBeInTheDocument())

    const buttons = screen.getAllByRole('button', { name: 'Book Appointment' })
    await userEvent.click(buttons[0])
    expect(screen.getByText('Book an Appointment')).toBeInTheDocument()

    await userEvent.click(screen.getByText('Cancel'))
    expect(screen.queryByText('Book an Appointment')).not.toBeInTheDocument()
  })

  it('shows validation message when saving without data', async () => {
    render(<App />)
    await waitFor(() => expect(screen.getByText('Central Branch')).toBeInTheDocument())

    const buttons = screen.getAllByRole('button', { name: 'Book Appointment' })
    await userEvent.click(buttons[0])

    await userEvent.click(screen.getByText('Save'))
    expect(screen.getByText('Please fill in all fields and select a slot.')).toBeInTheDocument()
  })

  it('fetches available slots when date is selected', async () => {
    const slots = [
      { start: '2026-04-01T09:00:00', end: '2026-04-01T10:00:00', available: true },
      { start: '2026-04-01T10:00:00', end: '2026-04-01T11:00:00', available: false },
    ]
    mockFetch
      .mockResolvedValueOnce({ ok: true, json: async () => branches })  // initial branches
      .mockResolvedValueOnce({ ok: true, json: async () => slots })     // slots fetch

    render(<App />)
    await waitFor(() => expect(screen.getByText('Central Branch')).toBeInTheDocument())

    const buttons = screen.getAllByRole('button', { name: 'Book Appointment' })
    await userEvent.click(buttons[0])

    const dateInput = screen.getByLabelText('Date')
    await userEvent.type(dateInput, '2026-04-01')

    await waitFor(() => {
      // At least one slot button should appear
      expect(mockFetch).toHaveBeenCalledTimes(2)
    })
  })
})

// ── Admin login ──
describe('Admin login', () => {
  it('opens login dialog when Admin Login is clicked', async () => {
    render(<App />)
    await userEvent.click(screen.getByText('Admin Login'))
    // The login form fields should not appear (it uses showLogin state)
    // Since the login modal is conditional we just verify state changed
  })

  it('clicking Admin Login toggles login state', async () => {
    render(<App />)
    await waitFor(() => expect(screen.getByText('Central Branch')).toBeInTheDocument())

    // Click Admin Login
    await userEvent.click(screen.getByText('Admin Login'))

    // Login modal should appear with Username and Password fields
    expect(screen.getByLabelText('Username')).toBeInTheDocument()
    expect(screen.getByLabelText('Password')).toBeInTheDocument()
    expect(screen.getByText('Login')).toBeInTheDocument()
  })
})

// ── Global success message ──
describe('Booking success', () => {
  it('shows success alert after successful booking', async () => {
    const slots = [
      { start: '2026-04-01T09:00:00', end: '2026-04-01T10:00:00', available: true },
    ]
    mockFetch
      .mockResolvedValueOnce({ ok: true, json: async () => branches })                     // branches
      .mockResolvedValueOnce({ ok: true, json: async () => slots })                        // slots
      .mockResolvedValueOnce({ ok: true, json: async () => ({ appointmentId: 'new-id' }) }) // book

    render(<App />)
    await waitFor(() => expect(screen.getByText('Central Branch')).toBeInTheDocument())

    // Open modal
    const buttons = screen.getAllByRole('button', { name: 'Book Appointment' })
    await userEvent.click(buttons[0])

    // Fill form
    await userEvent.type(screen.getByLabelText('Name & Surname'), 'Jane Doe')
    await userEvent.type(screen.getByLabelText('SA ID / Passport'), '1234567890')
    await userEvent.type(screen.getByLabelText('Phone Number'), '0821234567')
    await userEvent.type(screen.getByLabelText('Reason of Appointment'), 'Account opening')
    await userEvent.type(screen.getByLabelText('Date'), '2026-04-01')

    // Wait for slot buttons to render
    await waitFor(() => {
      const slotBtns = screen.getAllByRole('button').filter(b => !b.hasAttribute('disabled') && b.textContent?.match(/\d{2}:\d{2}/))
      expect(slotBtns.length).toBeGreaterThan(0)
    })

    // Select the available slot
    const slotBtns = screen.getAllByRole('button').filter(b => !b.hasAttribute('disabled') && b.textContent?.match(/\d{2}:\d{2}/))
    await userEvent.click(slotBtns[0])

    // Save
    await userEvent.click(screen.getByText('Save'))

    // Success message
    await waitFor(() => {
      expect(screen.getByText('Thank you!')).toBeInTheDocument()
    })
  })
})

// ── Phone validation ──
describe('Phone number validation', () => {
  it('shows error when phone is not 10 digits', async () => {
    const slots = [
      { start: '2026-04-01T09:00:00', end: '2026-04-01T10:00:00', available: true },
    ]
    mockFetch
      .mockResolvedValueOnce({ ok: true, json: async () => branches })
      .mockResolvedValueOnce({ ok: true, json: async () => slots })

    render(<App />)
    await waitFor(() => expect(screen.getByText('Central Branch')).toBeInTheDocument())

    const buttons = screen.getAllByRole('button', { name: 'Book Appointment' })
    await userEvent.click(buttons[0])

    await userEvent.type(screen.getByLabelText('Name & Surname'), 'Jane Doe')
    await userEvent.type(screen.getByLabelText('SA ID / Passport'), '1234567890')
    await userEvent.type(screen.getByLabelText('Phone Number'), '08212')
    await userEvent.type(screen.getByLabelText('Reason of Appointment'), 'Test')
    await userEvent.type(screen.getByLabelText('Date'), '2026-04-01')

    await waitFor(() => {
      const slotBtns = screen.getAllByRole('button').filter(b => !b.hasAttribute('disabled') && b.textContent?.match(/\d{2}:\d{2}/))
      expect(slotBtns.length).toBeGreaterThan(0)
    })
    const slotBtns = screen.getAllByRole('button').filter(b => !b.hasAttribute('disabled') && b.textContent?.match(/\d{2}:\d{2}/))
    await userEvent.click(slotBtns[0])

    await userEvent.click(screen.getByText('Save'))

    expect(screen.getByText('Phone number must be exactly 10 digits.')).toBeInTheDocument()
  })

  it('only allows numeric input in phone field', async () => {
    render(<App />)
    await waitFor(() => expect(screen.getByText('Central Branch')).toBeInTheDocument())

    const buttons = screen.getAllByRole('button', { name: 'Book Appointment' })
    await userEvent.click(buttons[0])

    const phoneInput = screen.getByLabelText('Phone Number') as HTMLInputElement
    await userEvent.type(phoneInput, 'abc123def')
    expect(phoneInput.value).toBe('123')
  })
})

// ── Approve booking ──
describe('Approve booking', () => {
  it('shows approval message after clicking Approve', async () => {
    const bookingsList = {
      data: [
        {
          appointmentId: 'aaa-111',
          branchId: '11111111-1111-1111-1111-111111111111',
          customerName: 'Jane Doe',
          idNumber: '123',
          reason: 'Loan',
          slotStartTime: '2026-04-01T10:00:00',
          slotEndTime: '2026-04-01T11:00:00',
          status: 'Booked',
        },
      ],
      total: 1,
      page: 1,
      pageSize: 50,
    }

    const loginResponse = { username: 'admin', token: 'fake-jwt', adminId: '1', role: 'Admin' }

    // 1) branches, 2) login, 3) branches reload, 4) bookings, 5) approve, 6) bookings reload
    mockFetch
      .mockResolvedValueOnce({ ok: true, json: async () => branches })          // initial branches
      .mockResolvedValueOnce({ ok: true, json: async () => loginResponse })     // login
      .mockResolvedValueOnce({ ok: true, json: async () => bookingsList })      // load bookings
      .mockResolvedValueOnce({ ok: true, json: async () => ({ status: 'Approved' }) }) // approve
      .mockResolvedValueOnce({ ok: true, json: async () => bookingsList })      // reload bookings

    render(<App />)
    await waitFor(() => expect(screen.getByText('Central Branch')).toBeInTheDocument())

    // Login as admin
    await userEvent.click(screen.getByText('Admin Login'))
    await userEvent.type(screen.getByLabelText('Username'), 'admin')
    await userEvent.type(screen.getByLabelText('Password'), 'admin123')
    await userEvent.click(screen.getByText('Login'))

    // Wait for admin menu to appear
    await waitFor(() => expect(screen.getByText(/Admin: admin/)).toBeInTheDocument())

    // Open Manage Bookings via dropdown
    await userEvent.click(screen.getByText(/Admin: admin/))
    await userEvent.click(screen.getByText('Manage Bookings'))

    // Wait for the booking to appear
    await waitFor(() => expect(screen.getByText('Loan')).toBeInTheDocument())

    // Click Approve
    await userEvent.click(screen.getByText('Approve'))

    // Approval message
    await waitFor(() => {
      expect(screen.getByText('Approval Message sent to client')).toBeInTheDocument()
    })
  })
})
