import React, { useEffect, useState } from 'react'

const API = import.meta.env.VITE_API_URL || '/api'

// ────────────────────────── Types ──────────────────────────
interface Branch {
  branchId: string
  name: string
  city: string
  address: string
  workingHoursStart: string
  workingHoursEnd: string
  timezone?: string
}

interface Slot {
  start: string
  end: string
  available: boolean
}

interface AppointmentRow {
  appointmentId: string
  branchId: string
  customerName: string
  idNumber: string
  reason: string
  slotStartTime: string
  slotEndTime: string
  status: string
}

// ────────────────────────── App ──────────────────────────
export default function App() {
  // --- branches ---
  const [branches, setBranches] = useState<Branch[]>([])
  const [search, setSearch] = useState('')

  // --- book appointment modal ---
  const [bookBranch, setBookBranch] = useState<Branch | null>(null)
  const [bookName, setBookName] = useState('')
  const [bookId, setBookId] = useState('')
  const [bookPhone, setBookPhone] = useState('')
  const [bookPhoneErr, setBookPhoneErr] = useState('')
  const [bookReason, setBookReason] = useState('')
  const [bookDate, setBookDate] = useState('')
  const [slots, setSlots] = useState<Slot[]>([])
  const [selectedSlot, setSelectedSlot] = useState<Slot | null>(null)
  const [bookMsg, setBookMsg] = useState('')
  const [globalSuccess, setGlobalSuccess] = useState('')

  // --- admin ---
  const [admin, setAdmin] = useState<{ username: string; token: string } | null>(null)
  const [showLogin, setShowLogin] = useState(false)
  const [loginUser, setLoginUser] = useState('')
  const [loginPass, setLoginPass] = useState('')
  const [loginErr, setLoginErr] = useState('')
  const [adminView, setAdminView] = useState<'menu' | 'addBranch' | 'manage'>('menu')

  // --- add branch ---
  const [newBranchName, setNewBranchName] = useState('')
  const [newBranchCity, setNewBranchCity] = useState('')
  const [newBranchStart, setNewBranchStart] = useState('09:00')
  const [newBranchEnd, setNewBranchEnd] = useState('17:00')
  const [branchMsg, setBranchMsg] = useState('')

  // --- manage bookings ---
  const [bookings, setBookings] = useState<(AppointmentRow & { branchName?: string; branchCity?: string })[]>([])
  const [sortCol, setSortCol] = useState<string>('branchName')
  const [sortAsc, setSortAsc] = useState(true)

  // ── fetch branches ──
  const loadBranches = () =>
    fetch(`${API}/branches`)
      .then(r => r.json())
      .then(d => setBranches(Array.isArray(d) ? d : []))
      .catch(() => setBranches([]))

  useEffect(() => { loadBranches() }, [])

  // ── fetch slots when date changes ──
  useEffect(() => {
    if (!bookBranch || !bookDate) { setSlots([]); return }
    fetch(`${API}/branches/${bookBranch.branchId}/available-slots?date=${bookDate}`)
      .then(r => r.json())
      .then(d => { setSlots(Array.isArray(d) ? d : []); setSelectedSlot(null) })
      .catch(() => setSlots([]))
  }, [bookBranch, bookDate])

  // helper for admin-authenticated fetch
  const adminHeaders = (): Record<string, string> => {
    const h: Record<string, string> = { 'Content-Type': 'application/json' }
    if (admin?.token) h['Authorization'] = `Bearer ${admin.token}`
    return h
  }

  // ── fetch bookings for admin ──
  const loadBookings = () =>
    fetch(`${API}/appointments?excludeStatus=Resolved`, { headers: adminHeaders() })
      .then(r => r.json())
      .then((resp: any) => {
        const arr = Array.isArray(resp) ? resp : Array.isArray(resp?.data) ? resp.data : []
        const enriched = arr.map((a: AppointmentRow) => {
          const br = branches.find(b => b.branchId === a.branchId)
          return { ...a, branchName: br?.name ?? '', branchCity: br?.city ?? '' }
        })
        setBookings(enriched)
      })
      .catch(() => setBookings([]))

  // ── handlers ──
  const openBookModal = (b: Branch) => {
    setBookBranch(b); setBookName(''); setBookId(''); setBookPhone(''); setBookPhoneErr(''); setBookReason('')
    setBookDate(''); setSlots([]); setSelectedSlot(null); setBookMsg('')
  }

  const saveAppointment = async () => {
    if (!bookBranch || !selectedSlot || !bookName || !bookId || !bookPhone || !bookReason) {
      setBookMsg('Please fill in all fields and select a slot.')
      return
    }
    if (!/^\d{10}$/.test(bookPhone)) {
      setBookPhoneErr('Phone number must be exactly 10 digits.')
      return
    }
    const body = {
      branchId: bookBranch.branchId,
      customerName: bookName,
      idNumber: bookId,
      phone: bookPhone,
      reason: bookReason,
      slotStartTime: selectedSlot.start,
      slotEndTime: selectedSlot.end,
    }
    try {
      const res = await fetch(`${API}/appointments`, {
        method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(body)
      })
      if (res.ok) {
        setBookBranch(null)
        setGlobalSuccess('Your appointment has been successfully booked. We look forward to welcoming you at our branch and assisting you with your banking needs.')
        setTimeout(() => setGlobalSuccess(''), 8000)
      } else {
        const err = await res.json().catch(() => null)
        setBookMsg(err?.message ?? 'Failed to book appointment.')
      }
    } catch {
      setBookMsg('Unable to connect to server. Please try again.')
    }
  }

  const handleLogin = async () => {
    setLoginErr('')
    try {
      const res = await fetch(`${API}/admin/login`, {
        method: 'POST', headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ username: loginUser, password: loginPass })
      })
      if (res.ok) {
        const data = await res.json()
        setAdmin({ username: data.username, token: data.token })
        setShowLogin(false); setAdminView('menu')
        setLoginUser(''); setLoginPass('')
      } else { setLoginErr('Invalid credentials') }
    } catch {
      setLoginErr('Unable to connect to server. Please try again.')
    }
  }

  const handleLogout = () => { setAdmin(null); setAdminView('menu') }

  const saveBranch = async () => {
    setBranchMsg('')
    if (!newBranchName || !newBranchCity) { setBranchMsg('Name and City are required.'); return }
    const body = {
      name: newBranchName, city: newBranchCity,
      workingHoursStart: newBranchStart + ':00',
      workingHoursEnd: newBranchEnd + ':00',
      timezone: 'UTC'
    }
    try {
      const res = await fetch(`${API}/branches`, {
        method: 'POST', headers: adminHeaders(), body: JSON.stringify(body)
      })
      if (res.ok) {
        setBranchMsg('Branch added!'); setNewBranchName(''); setNewBranchCity('')
        loadBranches()
      } else { setBranchMsg('Failed to add branch.') }
    } catch {
      setBranchMsg('Unable to connect to server. Please try again.')
    }
  }

  const approveBooking = async (id: string) => {
    try {
      const res = await fetch(`${API}/appointments/${id}/approve`, { method: 'PATCH', headers: adminHeaders() })
      if (res.ok) {
        setGlobalSuccess('Approval Message sent to client')
        setTimeout(() => setGlobalSuccess(''), 5000)
      }
    } catch { /* ignore */ }
    loadBookings()
  }

  const resolveBooking = async (id: string) => {
    try {
      await fetch(`${API}/appointments/${id}/resolve`, { method: 'PATCH', headers: adminHeaders() })
    } catch { /* ignore */ }
    loadBookings()
  }

  // --- edit branch modal ---
  const [editBranch, setEditBranch] = useState<Branch | null>(null)
  const [editName, setEditName] = useState('')
  const [editCity, setEditCity] = useState('')
  const [editStart, setEditStart] = useState('09:00')
  const [editEnd, setEditEnd] = useState('17:00')
  const [editMsg, setEditMsg] = useState('')

  const openEditModal = (b: Branch) => {
    setEditBranch(b)
    setEditName(b.name ?? '')
    setEditCity(b.city ?? '')
    setEditStart((b.workingHoursStart ?? '09:00:00').substring(0, 5))
    setEditEnd((b.workingHoursEnd ?? '17:00:00').substring(0, 5))
    setEditMsg('')
  }

  const updateBranch = async () => {
    if (!editBranch) return
    if (!editName || !editCity) { setEditMsg('Name and City are required.'); return }
    const body = {
      name: editName, city: editCity,
      workingHoursStart: editStart + ':00',
      workingHoursEnd: editEnd + ':00',
      timezone: editBranch.timezone ?? 'UTC'
    }
    try {
      const res = await fetch(`${API}/branches/${editBranch.branchId}`, {
        method: 'PUT', headers: adminHeaders(), body: JSON.stringify(body)
      })
      if (res.ok) { setEditMsg('Branch updated!'); loadBranches(); setTimeout(() => setEditBranch(null), 600) }
      else { setEditMsg('Failed to update branch.') }
    } catch {
      setEditMsg('Unable to connect to server. Please try again.')
    }
  }

  const deleteBranch = async (id: string) => {
    if (!window.confirm('Are you sure you want to delete this branch?')) return
    try {
      await fetch(`${API}/branches/${id}`, { method: 'DELETE', headers: adminHeaders() })
    } catch { /* ignore */ }
    loadBranches()
  }

  const handleSort = (col: string) => {
    if (sortCol === col) setSortAsc(!sortAsc)
    else { setSortCol(col); setSortAsc(true) }
  }

  const sortedBookings = [...bookings].sort((a: any, b: any) => {
    const va = (a[sortCol] ?? '').toString().toLowerCase()
    const vb = (b[sortCol] ?? '').toString().toLowerCase()
    return sortAsc ? va.localeCompare(vb) : vb.localeCompare(va)
  })

  const filtered = branches.filter(b =>
    (b.name ?? '').toLowerCase().includes(search.toLowerCase()) ||
    (b.city ?? '').toLowerCase().includes(search.toLowerCase())
  )

  // ────────────────────────── Render ──────────────────────────
  return (
    <div className="min-vh-100 bg-light">
      {/* ── Navbar ── */}
      <nav className="navbar navbar-dark bg-primary px-3">
        <span className="navbar-brand mb-0 h1">Book Appointment</span>
        <div>
          {admin ? (
            <div className="dropdown">
              <button className="btn btn-outline-light dropdown-toggle" data-bs-toggle="dropdown">
                Admin: {admin.username}
              </button>
              <ul className="dropdown-menu dropdown-menu-end">
                <li><button className="dropdown-item" onClick={() => setAdminView('addBranch')}>Add a Branch</button></li>
                <li><button className="dropdown-item" onClick={() => { setAdminView('manage'); loadBookings() }}>Manage Bookings</button></li>
                <li><hr className="dropdown-divider" /></li>
                <li><button className="dropdown-item text-danger" onClick={handleLogout}>Logout</button></li>
              </ul>
            </div>
          ) : (
            <button className="btn btn-outline-light" onClick={() => { setShowLogin(true); setLoginErr('') }}>
              Admin Login
            </button>
          )}
        </div>
      </nav>

      <div className="container py-4">
        {/* ── Global success toast ── */}
        {globalSuccess && (
          <div className="alert alert-success alert-dismissible fade show" role="alert">
            <strong>Thank you!</strong> {globalSuccess}
            <button type="button" className="btn-close" aria-label="Close" onClick={() => setGlobalSuccess('')} />
          </div>
        )}
        {/* ── Admin: Add Branch view ── */}
        {admin && adminView === 'addBranch' && (
          <div className="card mb-4">
            <div className="card-header d-flex justify-content-between align-items-center">
              <h5 className="mb-0">Add a Branch</h5>
              <button className="btn btn-sm btn-outline-secondary" onClick={() => setAdminView('menu')}>Back</button>
            </div>
            <div className="card-body">
              <div className="row g-3">
                <div className="col-md-3">
                  <label htmlFor="addBranchName" className="form-label">Branch Name</label>
                  <input id="addBranchName" className="form-control" placeholder="Enter branch name" value={newBranchName} onChange={e => setNewBranchName(e.target.value)} />
                </div>
                <div className="col-md-3">
                  <label htmlFor="addBranchCity" className="form-label">City</label>
                  <input id="addBranchCity" className="form-control" placeholder="Enter city" value={newBranchCity} onChange={e => setNewBranchCity(e.target.value)} />
                </div>
                <div className="col-md-2">
                  <label htmlFor="addBranchStart" className="form-label">Start Hour</label>
                  <input id="addBranchStart" type="time" className="form-control" placeholder="09:00" value={newBranchStart} onChange={e => setNewBranchStart(e.target.value)} />
                </div>
                <div className="col-md-2">
                  <label htmlFor="addBranchEnd" className="form-label">End Hour</label>
                  <input id="addBranchEnd" type="time" className="form-control" placeholder="17:00" value={newBranchEnd} onChange={e => setNewBranchEnd(e.target.value)} />
                </div>
                <div className="col-md-2 d-flex align-items-end">
                  <button className="btn btn-primary w-100" onClick={saveBranch}>Save</button>
                </div>
              </div>
              {branchMsg && <div className="alert alert-info mt-3 mb-0">{branchMsg}</div>}
            </div>
          </div>
        )}

        {/* ── Admin: Manage Bookings view ── */}
        {admin && adminView === 'manage' && (
          <div className="card mb-4">
            <div className="card-header d-flex justify-content-between align-items-center">
              <h5 className="mb-0">Manage Bookings</h5>
              <button className="btn btn-sm btn-outline-secondary" onClick={() => setAdminView('menu')}>Back</button>
            </div>
            <div className="card-body p-0">
              <table className="table table-striped table-hover mb-0">
                <thead className="table-dark">
                  <tr>
                    {['branchName', 'branchCity', 'reason', 'status'].map(col => (
                      <th key={col} role="button" onClick={() => handleSort(col)} style={{ cursor: 'pointer' }}>
                        {{branchName: 'Branch Name', branchCity: 'City', reason: 'Reason', status: 'Status'}[col]}
                        {sortCol === col ? (sortAsc ? ' ▲' : ' ▼') : ''}
                      </th>
                    ))}
                    <th>Action</th>
                  </tr>
                </thead>
                <tbody>
                  {sortedBookings.length === 0 && (
                    <tr><td colSpan={5} className="text-center py-3">No open bookings.</td></tr>
                  )}
                  {sortedBookings.map(b => (
                    <tr key={b.appointmentId}>
                      <td>{b.branchName}</td>
                      <td>{b.branchCity}</td>
                      <td>{b.reason}</td>
                      <td><span className="badge bg-warning text-dark">{b.status}</span></td>
                      <td>
                        {b.status !== 'Approved' && (
                          <button className="btn btn-sm btn-primary me-2" onClick={() => approveBooking(b.appointmentId)}>
                            Approve
                          </button>
                        )}
                        <button className="btn btn-sm btn-success" onClick={() => resolveBooking(b.appointmentId)}>
                          Resolve
                        </button>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>
        )}

        {/* ── Branches DataGrid (always visible) ── */}
        <div className="card">
          <div className="card-header">
            <h5 className="mb-2">Branches</h5>
            <label htmlFor="branchSearch" className="visually-hidden">Search branches</label>
            <input
              id="branchSearch"
              type="text"
              className="form-control"
              placeholder="Search by branch name or city..."
              value={search}
              onChange={e => setSearch(e.target.value)}
            />
          </div>
          <div className="card-body p-0">
            <table className="table table-striped table-hover mb-0">
              <thead className="table-dark">
                <tr>
                  <th>Branch Name</th>
                  <th>City</th>
                  <th>Action</th>
                </tr>
              </thead>
              <tbody>
                {filtered.length === 0 && (
                  <tr><td colSpan={3} className="text-center py-3">No branches found.</td></tr>
                )}
                {filtered.map(b => (
                  <tr key={b.branchId}>
                    <td>{b.name}</td>
                    <td>{b.city}</td>
                    <td>
                      {!admin && (
                        <button className="btn btn-sm btn-primary" onClick={() => openBookModal(b)}>
                          Book Appointment
                        </button>
                      )}
                      {admin && (
                        <>
                          <button className="btn btn-sm btn-warning me-2" onClick={() => openEditModal(b)}>
                            Update
                          </button>
                          <button className="btn btn-sm btn-danger" onClick={() => deleteBranch(b.branchId)}>
                            Delete
                          </button>
                        </>
                      )}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
      </div>

      {/* ──────────── Book Appointment Modal ──────────── */}
      {bookBranch && (
        <div className="modal d-block" tabIndex={-1} style={{ backgroundColor: 'rgba(0,0,0,0.5)' }}>
          <div className="modal-dialog modal-lg modal-dialog-centered">
            <div className="modal-content">
              <div className="modal-header">
                <h5 className="modal-title">Book an Appointment</h5>
                <button className="btn-close" aria-label="Close" onClick={() => setBookBranch(null)} />
              </div>
              <div className="modal-body">
                <p className="text-muted">Branch: <strong>{bookBranch.name}</strong> — {bookBranch.city}</p>
                <div className="row g-3">
                  <div className="col-md-6">
                    <label htmlFor="bookName" className="form-label">Name &amp; Surname</label>
                    <input id="bookName" className="form-control" placeholder="Enter full name" value={bookName} onChange={e => setBookName(e.target.value)} />
                  </div>
                  <div className="col-md-6">
                    <label htmlFor="bookIdNum" className="form-label">SA ID / Passport</label>
                    <input id="bookIdNum" className="form-control" placeholder="Enter ID or passport number" value={bookId} onChange={e => setBookId(e.target.value)} />
                  </div>
                  <div className="col-md-6">
                    <label htmlFor="bookPhone" className="form-label">Phone Number</label>
                    <input id="bookPhone" className="form-control" placeholder="Enter 10-digit phone number" value={bookPhone} onChange={e => { setBookPhone(e.target.value.replace(/\D/g, '')); setBookPhoneErr('') }} maxLength={10} />
                    {bookPhoneErr && <div className="text-danger small mt-1">{bookPhoneErr}</div>}
                  </div>
                  <div className="col-12">
                    <label htmlFor="bookReason" className="form-label">Reason of Appointment</label>
                    <input id="bookReason" className="form-control" placeholder="Enter reason for visit" value={bookReason} onChange={e => setBookReason(e.target.value)} />
                  </div>
                  <div className="col-md-4">
                    <label htmlFor="bookDate" className="form-label">Date</label>
                    <input id="bookDate" type="date" className="form-control" placeholder="Select date" value={bookDate} min={new Date().toISOString().split('T')[0]} onChange={e => setBookDate(e.target.value)} />
                  </div>
                  <div className="col-md-8">
                    <label className="form-label">Available Slots (1 hour each)</label>
                    <div className="d-flex flex-wrap gap-2">
                      {slots.length === 0 && <span className="text-muted">Select a date to see available slots.</span>}
                      {slots.map(s => {
                        const t = new Date(s.start).toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' })
                        const isSelected = selectedSlot?.start === s.start
                        const isPast = new Date(s.start) <= new Date()
                        const canBook = s.available && !isPast
                        return (
                          <button
                            key={s.start}
                            disabled={!canBook}
                            className={`btn btn-sm ${isSelected ? 'btn-success' : canBook ? 'btn-outline-primary' : 'btn-outline-secondary'}`}
                            onClick={() => setSelectedSlot(s)}
                          >
                            {t}
                          </button>
                        )
                      })}
                    </div>
                  </div>
                </div>
                {bookMsg && <div className="alert alert-info mt-3 mb-0">{bookMsg}</div>}
              </div>
              <div className="modal-footer">
                <button className="btn btn-secondary" onClick={() => setBookBranch(null)}>Cancel</button>
                <button className="btn btn-primary" onClick={saveAppointment}>Save</button>
              </div>
            </div>
          </div>
        </div>
      )}

      {/* ──────────── Update Branch Modal ──────────── */}
      {editBranch && (
        <div className="modal d-block" tabIndex={-1} style={{ backgroundColor: 'rgba(0,0,0,0.5)' }}>
          <div className="modal-dialog modal-dialog-centered">
            <div className="modal-content">
              <div className="modal-header">
                <h5 className="modal-title">Update Branch</h5>
                <button className="btn-close" aria-label="Close" onClick={() => setEditBranch(null)} />
              </div>
              <div className="modal-body">
                <div className="mb-3">
                  <label htmlFor="editBranchName" className="form-label">Branch Name</label>
                  <input id="editBranchName" className="form-control" placeholder="Enter branch name" value={editName} onChange={e => setEditName(e.target.value)} />
                </div>
                <div className="mb-3">
                  <label htmlFor="editBranchCity" className="form-label">City</label>
                  <input id="editBranchCity" className="form-control" placeholder="Enter city" value={editCity} onChange={e => setEditCity(e.target.value)} />
                </div>
                <div className="row g-3">
                  <div className="col-md-6">
                    <label htmlFor="editBranchStart" className="form-label">Start Working Hour</label>
                    <input id="editBranchStart" type="time" className="form-control" placeholder="09:00" value={editStart} onChange={e => setEditStart(e.target.value)} />
                  </div>
                  <div className="col-md-6">
                    <label htmlFor="editBranchEnd" className="form-label">End Working Hour</label>
                    <input id="editBranchEnd" type="time" className="form-control" placeholder="17:00" value={editEnd} onChange={e => setEditEnd(e.target.value)} />
                  </div>
                </div>
                {editMsg && <div className="alert alert-info mt-3 mb-0">{editMsg}</div>}
              </div>
              <div className="modal-footer">
                <button className="btn btn-secondary" onClick={() => setEditBranch(null)}>Cancel</button>
                <button className="btn btn-primary" onClick={updateBranch}>Save</button>
              </div>
            </div>
          </div>
        </div>
      )}

      {/* ──────────── Admin Login Modal ──────────── */}
      {showLogin && (
        <div className="modal d-block" tabIndex={-1} style={{ backgroundColor: 'rgba(0,0,0,0.5)' }}>
          <div className="modal-dialog modal-sm modal-dialog-centered">
            <div className="modal-content">
              <div className="modal-header">
                <h5 className="modal-title">Admin Login</h5>
                <button className="btn-close" aria-label="Close" onClick={() => setShowLogin(false)} />
              </div>
              <div className="modal-body">
                <div className="mb-3">
                  <label htmlFor="loginUsername" className="form-label">Username</label>
                  <input id="loginUsername" className="form-control" placeholder="Enter username" value={loginUser} onChange={e => setLoginUser(e.target.value)} />
                </div>
                <div className="mb-3">
                  <label htmlFor="loginPassword" className="form-label">Password</label>
                  <input id="loginPassword" type="password" className="form-control" placeholder="Enter password" value={loginPass} onChange={e => setLoginPass(e.target.value)} />
                </div>
                {loginErr && <div className="alert alert-danger py-1">{loginErr}</div>}
              </div>
              <div className="modal-footer">
                <button className="btn btn-secondary" onClick={() => setShowLogin(false)}>Cancel</button>
                <button className="btn btn-primary" onClick={handleLogin}>Login</button>
              </div>
            </div>
          </div>
        </div>
      )}
    </div>
  )
}
