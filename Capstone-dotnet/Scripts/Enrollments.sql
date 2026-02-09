CREATE TABLE IF NOT EXISTS enrollments (
    id SERIAL PRIMARY KEY,
    user_id INTEGER NOT NULL,
    policy_id INTEGER NOT NULL,
    status VARCHAR(50) NOT NULL DEFAULT 'Pending',
    enrolled_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    reviewed_at TIMESTAMP,
    FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE,
    FOREIGN KEY (policy_id) REFERENCES policy(id) ON DELETE CASCADE,
    UNIQUE(user_id, policy_id)
);

-- Create indexes for better query performance
CREATE INDEX IF NOT EXISTS idx_enrollments_user_id ON enrollments(user_id);
CREATE INDEX IF NOT EXISTS idx_enrollments_policy_id ON enrollments(policy_id);
CREATE INDEX IF NOT EXISTS idx_enrollments_status ON enrollments(status);
